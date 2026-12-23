// SPDX-License-Identifier: AGPL-3.0-only
using System;
using System.Linq;
using System.Collections.Generic;
namespace Motif;
// Shared by the plugin and the standalone timing test project. No game references here.
public sealed partial class Plugin {
 public sealed record SpeedKey(int At,int Percent,int RampMs=0,bool ResetNext=false);
 // Value returns instantaneous percent. Elapsed integrates the curve into animation milliseconds.
 // A linear ramp contributes the area of a trapezoid. Fit overrides replace only their overlap.
 internal sealed class Curve {
 readonly record struct Segment(int At,double Start,double Target,int Ramp){
 public double AtTime(int t)=>Ramp==0?Target:Start+(Target-Start)*Math.Clamp(((double)t-At)/Ramp,0,1);
 public double Area(int t){
 double x=Math.Max(0,t-At),a=Math.Min(x,Ramp);
 return a*(Start+AtTime(At+(int)a))/2+(x-a)*Target;
 }
 }
 readonly List<Segment> parts=new(){new(0,100,100,0)};
 readonly Move[] fits;
 public Curve(SpeedKey[] keys,IEnumerable<int> starts,IEnumerable<Move> moves=null){
 fits=moves?.Where(Fitted).ToArray()??[];
 if(keys.Length==0)return;
 bool local=false;int i=0;
 var boundaries=starts.ToHashSet();foreach(int t in boundaries.Concat(keys.Select(k=>k.At)).Distinct().OrderBy(v=>v)){
 if(local&&boundaries.Contains(t)){parts.Add(new(t,100,100,0));local=false;}
 if(i<keys.Length&&keys[i].At==t){
 var k=keys[i++];parts.Add(new(t,parts[^1].AtTime(t),k.Percent,k.RampMs));local=k.ResetNext;
 }
 }
 }
 int Index(int t){int l=0,h=parts.Count;while(l+1<h){int m=(l+h)/2;if(parts[m].At<=t)l=m;else h=m;}return l;}
 public float Value(int t){
 foreach(var m in fits)if(t>=m.At&&t-m.At<m.Length)return (float)FitRate(m);
 return (float)parts[Index(t)].AtTime(t);
 }
 public double Elapsed(int a,int b){
 double total=BaseElapsed(a,b);
 foreach(var m in fits){int lo=Math.Max(a,m.At),hi=Math.Min(b,m.At+m.Length);
 if(hi>lo)total+=(hi-lo)*FitRate(m)/100-BaseElapsed(lo,hi);}
 return total;
 }
 double BaseElapsed(int a,int b){
 double area=0;
 for(int i=Index(a);i<parts.Count&&parts[i].At<b;i++){
 var part=parts[i];int end=i+1<parts.Count?Math.Min(b,parts[i+1].At):b;
 area+=part.Area(end)-part.Area(a);
 }
 return area/100;
 }
 public long Finish(int start,int at,int loop,int limit){
 double goal=Math.Ceiling(Elapsed(start,at)/loop-1e-9)*loop;
 int low=at,high=limit;
 while(low<high){int mid=low+(high-low)/2;if(Elapsed(start,mid)+1e-6>=goal)high=mid;else low=mid+1;}
 return low;
 }
 }
  // Source-loop coordinates in milliseconds. They do not move when a block moves on the timeline.
  public sealed record DanceRange(int InMs,int OutMs){
 public int SpanMs=>OutMs-InMs;
 public bool Fits(int duration)=>InMs>=0&&OutMs<=3600000&&OutMs>=InMs+250L&&OutMs<=duration;
 public double Position(double elapsed)=>InMs+Math.Max(0,elapsed)%SpanMs;
 }
 public enum TimingMode {Fixed,Full,Fit}
 static int SourceMs(Move m)=>m.Range?.SpanMs??m.LoopMs;
 internal static TimingMode ModeOf(Move m)=>m.Timing??(SourceMs(m)>0&&m.Length==SourceMs(m)?TimingMode.Full:TimingMode.Fixed);
 static bool Fitted(Move m)=>m.Timing==TimingMode.Fit;
 static double FitRate(Move m)=>100d*SourceMs(m)/m.Length;
 internal static int PassLength(Curve curve,int at,int source){
 if(at<0||source<=0)return 0;
 // Holds can last arbitrarily long. A pass must finish within the remaining set clock.
 int lo=0,hi=int.MaxValue-at;
 if(curve.Elapsed(at,at+hi)+1e-6<source)return 0;
 while(lo<hi){int mid=lo+(hi-lo)/2;if(curve.Elapsed(at,at+mid)+1e-6>=source)hi=mid;else lo=mid+1;}
 return lo;
 }
 // At and Length are set milliseconds. SourceKey distinguishes two mods attached to the same emote.
 // A saved block retains its own ID even if a later library edit changes the mapping.
 public readonly record struct ExpressionCue(int OffsetMs,int EmoteId);
 public sealed record Move(int Id,string Name,int At,int Length,bool Wait=false,int LoopMs=0){
 public ExpressionCue[] Expressions{get;init;}=[];
 // Deserialization creates fresh arrays. Compare the actual cue values for edit history.
 (int,string,int,int,bool,int,TimingMode?,DanceRange,string) Details=>(Id,Name,At,Length,Wait,LoopMs,Timing,Range,SourceKey);
 public bool Equals(Move other)=>other is not null&&Details.Equals(other.Details)&&Expressions.AsSpan().SequenceEqual(other.Expressions);
 public override int GetHashCode()=>Details.GetHashCode();
 // Replacing a cue at the same offset is a single undoable edit.
 public Move WithExpression(int offset,int emote){
 if(offset<0||offset>=Length)throw new ArgumentOutOfRangeException(nameof(offset));
 return this with{Expressions=Expressions.Where(e=>e.OffsetMs!=offset).Append(new ExpressionCue(offset,emote)).OrderBy(e=>e.OffsetMs).ToArray()};
 }
 public TimingMode? Timing{get;init;}public DanceRange Range{get;init;} public string SourceKey{get;init;}="";}
}
