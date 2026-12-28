// #19529 speed limiter, #20756/#21522 and #22263/#21816 air gravity.
// Keys are time, value, tangent in and tangent out, loaded from sharedassets2.
namespace OriHall {
public partial class Bridge {
 static readonly float[] airForward144={0f,0f,0f,0f,0.25f,1f,-0.125909567f,-0.125909567f,1f,1f,0f,0f};
 static readonly float[] airBackward144={0f,0f,0f,0f,0.350000024f,1f,0.000649690628f,0.000649690628f,0.647105455f,1.00075614f,0f,0f};
 static readonly float[] maxSpeed144={0f,1f,0f,0f,0.099999994f,0f,0.0198407415f,0.0198407415f,0.75f,0f,0.0173142664f,0.0173142664f,0.843205929f,0.69320482f,5.79327345f,5.79327345f,1f,1f,0f,0f};
}
}
