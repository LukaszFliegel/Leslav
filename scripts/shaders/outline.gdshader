shader_type spatial;
render_mode unshaded, cull_front, depth_draw_always; // Front face cull so expanded back-faces outline original

// Uniforms
uniform vec4 outline_color : source_color = vec4(0.1, 0.8, 1.0, 1.0); // Outline color
uniform float outline_width = 0.03;            // Base expansion in world units
uniform float outline_width_screen = 0.0;      // Extra expansion in screen space (pixels) (0 to disable)
uniform bool pulse_enabled = false;            // Animate outline width
uniform float pulse_speed = 2.0;               // Pulses per second
uniform float pulse_amplitude = 0.5;           // Fraction of outline_width (0..1)

// Optional fade with distance (prevents thick outline when far)
uniform bool distance_fade_enabled = true;
uniform float distance_start = 25.0;  // Start fading outline past this distance
uniform float distance_end = 60.0;    // Fully faded by this distance

// Internals
varying float v_fade;

void vertex() {
	float dist = length((MODELVIEW_MATRIX * vec4(VERTEX,1.0)).xyz);
	float fade = 1.0;
	if (distance_fade_enabled) {
		fade = clamp(1.0 - (dist - distance_start)/(distance_end - distance_start), 0.0, 1.0);
	}
	v_fade = fade;

	float w = outline_width;
	if (pulse_enabled) {
		float t = TIME * pulse_speed * 6.2831853; // 2π
		w *= (1.0 + pulse_amplitude * sin(t));
	}
	w *= fade;

	// World-space expansion along normals
	VERTEX += NORMAL * w;

	// Optional screen-space extra expansion: shift position outward in clip space
	if (outline_width_screen > 0.0) {
		vec4 clip = PROJECTION_MATRIX * MODELVIEW_MATRIX * vec4(VERTEX, 1.0);
		vec3 n_view = normalize((MODELVIEW_MATRIX * vec4(NORMAL,0.0)).xyz);
		// Project normal roughly into screen XY (ignore perspective correctness for simplicity)
		vec2 n_screen = normalize((PROJECTION_MATRIX * vec4(n_view,0.0)).xy);
		float pixelScale = outline_width_screen / 1024.0; // Assume nominal viewport height; tweak in material
		clip.xy += n_screen * pixelScale * clip.w;
		VERTEX = ((inverse(MODELVIEW_MATRIX) * inverse(PROJECTION_MATRIX)) * clip).xyz; // Back to object space approx
	}
}

void fragment() {
	ALBEDO = outline_color.rgb;
	ALPHA = outline_color.a * v_fade;
}

//void light() {
//	// Called for every pixel for every light affecting the material.
//	// Uncomment to replace the default light processing function with this one.
//}
