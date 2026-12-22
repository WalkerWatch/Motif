// SPDX-License-Identifier: AGPL-3.0-only
const test=require('node:test'), assert=require('node:assert/strict');
const http=require('node:http'), {once}=require('node:events');
const host='a'.repeat(32), unknown='b'.repeat(32);
test('Motif relay on loopback',async t=>{
  await t.test('startup validates host keys and defaults to loopback',t=>{
    const entry=require.resolve('../relay/relay.cjs');
    process.env.MOTIF_HOST_KEY='invalid';
    assert.throws(()=>require(entry),/host key/);
    delete process.env.MOTIF_HOST_KEY;
    delete process.env.MOTIF_PORT;
    // Check defaults without binding a real port or writing a generated key to logs.
    let generated=false;
    t.mock.method(console,'log',line=>{if(/^Host key .*: [a-f0-9]{32}$/.test(line))generated=true;});
    t.mock.method(http.Server.prototype,'listen',function(port,address,ready){
      assert.equal(port,17871);
      assert.equal(address,'127.0.0.1');
      this.address=()=>({port});
      ready();
      return this;
    });
    require(entry);
    delete require.cache[entry];
    assert.ok(generated);
  });
  process.env.MOTIF_PORT='0';
  process.env.MOTIF_HOST_KEY=host;
  let server;
  const create=http.createServer;
  const capture=t.mock.method(http,'createServer',(...args)=>server=create(...args));
  require('../relay/relay.cjs');
  capture.mock.restore();
  t.after(()=>{ server.closeAllConnections(); server.close(); });
  await once(server,'listening');
  const url='http://127.0.0.1:'+server.address().port;
  const send=(op,key,body,headers={})=>fetch(url+'/'+op,{
    method:op==='listen'?'GET':'POST',headers:{Authorization:'Bearer '+key,...headers},body
  });
  const expect=async(status,...args)=>assert.equal((await send(...args)).status,status);
  const room=async op=>{
    const r=await send(op,host);
    assert.equal(r.status,200);
    const text=await r.text();
    return [text.slice(0,32),text.slice(32)];
  };
  await t.test('creation credentials, origins and capacity',async()=>{
    await expect(403,'create','invalid');
    await expect(403,'create',host,null,{Origin:'https://example.invalid'});
    await expect(403,'create',unknown);
    await expect(404,'listen',unknown);
    const rooms=await Promise.all(Array.from({length:4},()=>room('create')));
    await expect(429,'create',host);
    for(const [code,key] of rooms){
      await expect(403,'end',code);
      await expect(200,'end',key);
      await expect(404,'listen',code);
    }
  });
  for(const [op,size] of [['create',22054],['create-set',22062],['create-sync',22074],['create-position',22082]]){
    await t.test(op+' delivers compatible frames and rejects replay',async()=>{
      const [code,key]=await room(op);
      const readers=[];
      for(let i=0;i<10;i++){
        const headers=i===0?{}:{'X-Motif-Sync':'3','X-Motif-Position':i===1?'0':'1'};
        const r=await send('listen',code,null,headers);
        const len=Math.min(size,[22062,22074,22082][Math.min(2,i)]);
        assert.equal(+r.headers.get('X-Motif-Format'),[0,22054,22062,22074,22082].indexOf(len));
        readers.push([r.arrayBuffer(),len]);
      }
      await expect(429,'listen',code);
      await expect(400,'audio',key,Buffer.alloc(8));
      const frame=Buffer.alloc(size);
      for(const [offset,value] of [[4,0xffffffff],[8,8],[22062,65536],[22066,10001],[22070,0xffffffff],[22074,1],[22078,3600001]]){
        if(size===22054||offset+4>size)continue;
        frame.writeUInt32LE(value,offset);
        await expect(409,'audio',key,frame);
        frame.writeUInt32LE(0,offset);
      }
      if(size===22082){
        frame.writeUInt32LE(2000,22078);
        frame.writeUInt32LE(2000,22074);
        await expect(409,'audio',key,frame);
        frame.writeUInt32LE(1999,22074);
      }
      await expect(200,'audio',key,frame);
      await expect(409,'audio',key,frame);
      await expect(200,'end',key);
      for(const [read,len] of readers)assert.deepEqual(Buffer.from(await read),frame.subarray(0,len));
    });
  }
  await t.test('bad streams and disconnected listeners cannot block delivery',async()=>{
    // Inject transport failures at the HTTP boundary without disrupting the loopback socket.
    const handle=server.listeners('request')[0];
    const [code,key]=await room('create');
    const reply={writeHead(s){this.status=s},end(){},destroy(){this.closed=true}};
    const req={method:'POST',url:'/audio',headers:{authorization:'Bearer '+key,'content-length':'22054'}};
    await handle({...req,async *[Symbol.asyncIterator](){yield Buffer.alloc(1)}},reply);
    assert.equal(reply.status,409);
    await handle({...req,async *[Symbol.asyncIterator](){throw Error('disconnect')}},reply);
    assert.ok(reply.closed);
    const slow={...reply,closed:false,writableLength:150000,flushHeaders(){},on(){}};
    await handle({method:'GET',url:'/listen',headers:{authorization:'Bearer '+code}},slow);
    await expect(200,'audio',key,Buffer.alloc(22054));
    assert.ok(slow.closed);
    await handle({...req,async *[Symbol.asyncIterator](){
      await expect(200,'end',key);
      yield Buffer.alloc(22054);
    }},reply);
    assert.equal(reply.status,409);
  });
  await t.test('upload burst limit and stalled publisher cleanup',async()=>{
    const [code,key]=await room('create');
    const f=Buffer.alloc(22054);
    for(let i=0;i<6;i++){f.writeUInt32LE(i);await expect(i===5?429:200,'audio',key,f);}
    await new Promise(resolve=>setTimeout(resolve,5700));
    await expect(404,'listen',code);
  });
});
