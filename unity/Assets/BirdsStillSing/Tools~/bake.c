// How much of the sky every point of a set can see, and what colour the things in its way throw back.
// kit.py compiles this by itself. bake(): triangles in (9 floats and a colour each), points in, for every point: open 0..1, colour thrown back.
#include <math.h>
#include <pthread.h>
#include <stdlib.h>
#include <string.h>
typedef struct { float lo[3], hi[3]; int a, n; } Box; // n triangles from a on, or n = 0 and the two halves are at a and a + 1
static Box *bx; static int nb; static int *ord; static const float *T, *TC;
static float *cen;
static int axis;
static int cmp(const void *a, const void *b) { float d = cen[*(const int *)a * 3 + axis] - cen[*(const int *)b * 3 + axis]; return d < 0 ? -1 : d > 0; }
static void split(int k, int a, int n) {
  Box *b = bx + k; float cl[3] = {1e30f, 1e30f, 1e30f}, ch[3] = {-1e30f, -1e30f, -1e30f};
  for (int i = 0; i < 3; i++) { b->lo[i] = 1e30f; b->hi[i] = -1e30f; }
  for (int j = a; j < a + n; j++) { const float *t = T + ord[j] * 9;
    for (int v = 0; v < 3; v++) for (int i = 0; i < 3; i++) { float x = t[v * 3 + i]; if (x < b->lo[i]) b->lo[i] = x; if (x > b->hi[i]) b->hi[i] = x; }
    for (int i = 0; i < 3; i++) { float x = cen[ord[j] * 3 + i]; if (x < cl[i]) cl[i] = x; if (x > ch[i]) ch[i] = x; } }
  if (n <= 4) { b->a = a; b->n = n; return; }
  axis = 0; for (int i = 1; i < 3; i++) if (ch[i] - cl[i] > ch[axis] - cl[axis]) axis = i;
  qsort(ord + a, n, sizeof(int), cmp);
  int q = nb; nb += 2; b->a = q; b->n = 0; split(q, a, n / 2); split(q + 1, a + n / 2, n - n / 2);
}
static float ray(const float *o, const float *d, float far, int *hit) {
  float inv[3]; for (int i = 0; i < 3; i++) inv[i] = 1 / (fabsf(d[i]) < 1e-9f ? 1e-9f : d[i]);
  int st[64], sp = 0; st[sp++] = 0; *hit = -1;
  while (sp) { const Box *b = bx + st[--sp]; float t0 = 0, t1 = far;
    for (int i = 0; i < 3; i++) { float a = (b->lo[i] - o[i]) * inv[i], c = (b->hi[i] - o[i]) * inv[i]; if (a > c) { float s = a; a = c; c = s; } if (a > t0) t0 = a; if (c < t1) t1 = c; }
    if (t0 > t1) continue;
    if (!b->n) { st[sp++] = b->a; st[sp++] = b->a + 1; continue; }
    for (int j = b->a; j < b->a + b->n; j++) { const float *t = T + ord[j] * 9; float e[3], f[3], p[3], s[3], q[3];
      for (int i = 0; i < 3; i++) { e[i] = t[3 + i] - t[i]; f[i] = t[6 + i] - t[i]; s[i] = o[i] - t[i]; }
      p[0] = d[1] * f[2] - d[2] * f[1]; p[1] = d[2] * f[0] - d[0] * f[2]; p[2] = d[0] * f[1] - d[1] * f[0];
      float det = e[0] * p[0] + e[1] * p[1] + e[2] * p[2]; if (fabsf(det) < 1e-12f) continue;
      float iv = 1 / det, u = (s[0] * p[0] + s[1] * p[1] + s[2] * p[2]) * iv; if (u < 0 || u > 1) continue;
      q[0] = s[1] * e[2] - s[2] * e[1]; q[1] = s[2] * e[0] - s[0] * e[2]; q[2] = s[0] * e[1] - s[1] * e[0];
      float v = (d[0] * q[0] + d[1] * q[1] + d[2] * q[2]) * iv; if (v < 0 || u + v > 1) continue;
      float r = (f[0] * q[0] + f[1] * q[1] + f[2] * q[2]) * iv; if (r > 1e-4f && r < far) { far = r; *hit = ord[j]; } } }
  return far;
}
typedef struct { int a, b, rays; const float *p, *n; float far; float *out; } Job;
static void *work(void *x) {
  Job *w = x;
  for (int i = w->a; i < w->b; i++) { const float *n = w->n + i * 3; float t[3], b[3], o[3], open = 0, c[3] = {0, 0, 0}, l;
    if (fabsf(n[1]) < .9f) { t[0] = n[2]; t[1] = 0; t[2] = -n[0]; } else { t[0] = 0; t[1] = -n[2]; t[2] = n[1]; }
    l = sqrtf(t[0] * t[0] + t[1] * t[1] + t[2] * t[2]); for (int k = 0; k < 3; k++) t[k] /= l;
    b[0] = n[1] * t[2] - n[2] * t[1]; b[1] = n[2] * t[0] - n[0] * t[2]; b[2] = n[0] * t[1] - n[1] * t[0];
    for (int k = 0; k < 3; k++) o[k] = w->p[i * 3 + k] + n[k] * .004f;
    for (int r = 0; r < w->rays; r++) { // spread evenly, more of them straight ahead
      float u = (r + .5f) / w->rays, a = r * 2.39996323f, s = sqrtf(u) * .985f, z = sqrtf(1 - s * s), d[3]; int h;
      for (int k = 0; k < 3; k++) d[k] = t[k] * s * cosf(a) + b[k] * s * sinf(a) + n[k] * z;
      float q = ray(o, d, w->far, &h); if (h < 0) { open += 1; continue; }
      float near = 1 - q / w->far; near *= sqrtf(near); open += 1 - near; for (int k = 0; k < 3; k++) c[k] += near * TC[h * 3 + k]; }
    w->out[i * 4] = open / w->rays; for (int k = 0; k < 3; k++) w->out[i * 4 + 1 + k] = c[k] / w->rays; }
  return 0;
}
void bake(int nt, const float *tri, const float *tcol, int nv, const float *p, const float *n, float far, int rays, float *out) {
  T = tri; TC = tcol; bx = malloc(sizeof(Box) * (2 * nt + 2)); ord = malloc(sizeof(int) * nt); cen = malloc(sizeof(float) * nt * 3); nb = 1;
  for (int i = 0; i < nt; i++) { ord[i] = i; for (int k = 0; k < 3; k++) cen[i * 3 + k] = (tri[i * 9 + k] + tri[i * 9 + 3 + k] + tri[i * 9 + 6 + k]) / 3; }
  split(0, 0, nt);
  pthread_t th[4]; Job j[4]; int m = 4;
  for (int i = 0; i < m; i++) { j[i] = (Job){(int)((long)nv * i / m), (int)((long)nv * (i + 1) / m), rays, p, n, far, out}; pthread_create(th + i, 0, work, j + i); }
  for (int i = 0; i < m; i++) pthread_join(th[i], 0);
  free(bx); free(ord); free(cen);
}
