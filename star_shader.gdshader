shader_type spatial;

render_mode cull_disabled;
render_mode unshaded;

uniform vec4 star_color : source_color = vec4(1.0, 1.0, 1.0, 1.0);
uniform float hue_amount : hint_range(0.0, 0.5) = 0.08;

uniform float base_radius : hint_range(0.02, 0.25) = 0.08;
uniform float ring_step : hint_range(0.01, 0.15) = 0.08;
uniform float feather : hint_range(0.001, 0.15) = 0.025;
uniform float size_variation : hint_range(0.0, 1.0) = 0.5;

uniform float twinkle_speed : hint_range(0.1, 8.0) = 2.2;
uniform float twinkle_amount : hint_range(0.0, 0.5) = 0.12;

varying vec3 instance_pos;

void vertex() {
	instance_pos = MODEL_MATRIX[3].xyz;
	MODELVIEW_MATRIX = VIEW_MATRIX * mat4(
		INV_VIEW_MATRIX[0],
		INV_VIEW_MATRIX[1],
		INV_VIEW_MATRIX[2],
		MODEL_MATRIX[3]
	);
}

float draw_circle(vec2 uv, float radius, float opacity) {
	float dist = length(uv - vec2(0.5));
	float mask = 1.0 - smoothstep(radius - feather, radius + feather, dist);
	return mask * opacity;
}

vec3 shift_hue(vec3 col, float shift) {
	const vec3 k = vec3(0.57735, 0.57735, 0.57735);
	float cos_a = cos(shift * 6.2831853);
	return col * cos_a + cross(k, col) * sin(shift * 6.2831853) + k * dot(k, col) * (1.0 - cos_a);
}

float hash13(vec3 p) {
	p = fract(p * 0.1031);
	p += dot(p, p.yzx + 33.33);
	return fract((p.x + p.y) * p.z);
}

void fragment() {
	float h = hash13(instance_pos);

	float size_scale = mix(1.0 - size_variation, 1.0 + size_variation, h);
	float r0 = base_radius * size_scale;
	float step_scaled = ring_step * size_scale;


	float alpha = 0.0;
	alpha = max(alpha, draw_circle(UV, r0,                   1.0));
	alpha = max(alpha, draw_circle(UV, r0 + step_scaled * 1.0, 0.55));
	alpha = max(alpha, draw_circle(UV, r0 + step_scaled * 2.0, 0.25));
	alpha = max(alpha, draw_circle(UV, r0 + step_scaled * 3.0, 0.10));

	vec3 shifted_rgb = shift_hue(star_color.rgb, (h - 0.5) * hue_amount);

	float wave = 0.5 + 0.5 * sin(TIME * twinkle_speed + h * 25.0);
	float shimmer = mix(1.0 - twinkle_amount, 1.0 + twinkle_amount, wave);
	
	ALBEDO = shifted_rgb * shimmer;
	ALPHA = alpha;
}
