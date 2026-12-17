using System.Runtime.CompilerServices;
using DenZ.DevelopmentTools.Monads;
using UnityEngine;

namespace DenZ.DevelopmentTools.Extensions
{
    public static class VectorInlineScaleExtension
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector3 ScaleWith(this Vector3 vector, Option<float> x = default, Option<float> y = default, Option<float> z = default)
        {
            var scaleVector = new Vector3(
                x.ReadOrDefaultTo(1f),
                y.ReadOrDefaultTo(1f),
                z.ReadOrDefaultTo(1f)
            );
            vector.Scale(scaleVector);
            return vector;
        }
    }
}