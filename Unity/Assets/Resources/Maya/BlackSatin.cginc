// The source satin's red channel follows the seams. Its neutral specular
// highlights stay brighter than the folds, even under a warm key light.
half3 blackSatin(half3 rgb)
{
    float mask = smoothstep(.49, .71, (rgb.r - rgb.g) / max(.025, rgb.r));
    float shine = .45 * rgb.b + .55 * rgb.g;
    half3 silk = half3(.105, .12, .16) * rgb.r + shine * .74 + rgb.r * rgb.r * .066;
    return lerp(rgb, silk, mask);
}
