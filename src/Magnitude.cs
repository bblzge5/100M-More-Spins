using System;
using System.Globalization;
using B = System.Numerics.BigInteger;

// 十进制科学计数。尾数保留约 15 位，指数和永久成长等级使用任意精度整数。
public struct N : IComparable<N> {
    public readonly double m;
    public readonly B e;
    public N(double value, B exp) {
        if (value < 0 || double.IsInfinity(value) || double.IsNaN(value)) throw new ArgumentOutOfRangeException("value");
        if (value==0) { m=0; e=0; return; }
        int f=(int)Math.Floor(Math.Log10(value));
        m=value/Math.Pow(10,f); e=exp+f;
        if(m>=10){m/=10;e++;} else if(m<1){m*=10;e--;}
    }
    public static implicit operator N(double x) {return new N(x,0);}
    public static N From(B x) {
        if (x<1000000000000000L) return (double)x;
        var s=x.ToString();return new N(double.Parse(s.Substring(0,15)),s.Length-15);
    }
    public static N Ten(B e) {return new N(1,e);}
    // 按千分之一数量级计算固定倍率的任意次幂，避免把大指数转换成 double。
    public static N Growth(int milli, B level) {
        B rem;
        B power=B.DivRem(level*milli,1000,out rem);
        return new N(Math.Pow(10,(double)rem/1000),power);
    }
    public static N operator *(N a,N b){return new N(a.m*b.m,a.e+b.e);}
    public static N operator /(N a,N b){return new N(a.m/b.m,a.e-b.e);}
    public static N operator +(N a,N b){
        if(a.m==0)return b;if(b.m==0)return a;
        if(a.e<b.e)return b+a;
        if(a.e-b.e>16)return a;
        return new N(a.m+b.m*Math.Pow(10,(double)(b.e-a.e)),a.e);
    }
    public static N operator -(N a,N b){
        if(a<=b)return 0;if(b.m==0||a.e-b.e>16)return a;
        return new N(Math.Max(0,a.m-b.m*Math.Pow(10,(double)(b.e-a.e))),a.e);
    }
    public int CompareTo(N n){
        if(m==0||n.m==0)return m.CompareTo(n.m);
        return e==n.e?m.CompareTo(n.m):e.CompareTo(n.e);
    }
    public static bool operator >(N a,N b){return a.CompareTo(b)>0;}
    public static bool operator <(N a,N b){return a.CompareTo(b)<0;}
    public static bool operator >=(N a,N b){return a.CompareTo(b)>=0;}
    public static bool operator <=(N a,N b){return a.CompareTo(b)<=0;}
    public double Small {get{return m==0||e< -300?0:e>300?1e301:m*Math.Pow(10,(double)e);}}
    public double Fraction(N target) {return this>=target?1:(this/target).Small;}
    public static string Short(B x){return x<1000000?x.ToString():From(x).F();}
    public string F(int digits=1) {
        if(m==0)return "0";
        if(e<4) return 
             (Math.Floor(Small*Math.Pow(10,digits)+1e-8)/Math.Pow(10,digits)).ToString(digits==0?"0":"0."+new string('#',digits));
        if(e<12&&L.id!=1)return (m*Math.Pow(10,(int)e%4)).ToString("0.##")+(e<8?"万":L.id==2?"億":"亿");
        return m.ToString("0.##")+"e"+(e<10000000?e.ToString():"("+Short(e)+")");
    }
    public override string ToString(){return m.ToString("R",CultureInfo.InvariantCulture)+"@"+e;}
    public static N Read(string s){var p=s.Split('@');return new N(double.Parse(p[0],CultureInfo.InvariantCulture),B.Parse(p[1]));}
}
