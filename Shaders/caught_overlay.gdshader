shader_type canvas_item;
render_mode unshaded;

uniform float elapsed = 0.0;

void fragment() {
	// Measure in screen-height units so the clear opening stays circular.
	vec2 centred = UV - vec2(0.5);
	centred.x *= SCREEN_PIXEL_SIZE.y / SCREEN_PIXEL_SIZE.x;
	float distance_from_centre = length(centred);
	float pulse = 0.5 + 0.5 * cos(elapsed * 6.283185 * 2.0);
	float radius = 0.20 + pulse * 0.01;
	// A wide feather replaces the hard circle and bright rim.
	float outside = smoothstep(radius, radius + 0.30, distance_from_centre);
	float fade_in = smoothstep(0.0, 0.25, elapsed);
	vec3 red = mix(vec3(0.12, 0.0, 0.003), vec3(0.36, 0.006, 0.012), pulse);
	COLOR = vec4(red, outside * (0.40 + pulse * 0.18) * fade_in);
}
