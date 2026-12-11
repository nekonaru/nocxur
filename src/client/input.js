// Keyboard and touch input. Keyboard: WASD or arrows to move, Space or Shift to dash,
// F to ultimate, Esc to pause. Touch: floating joystick on the left half, DOM buttons
// on the right half are handled by the UI layer.

export class InputState {
  constructor(canvas) {
    this.moveX = 0;
    this.moveY = 0;
    this.dash = false;
    this.ultimate = false;
    this.keys = new Set();
    this.stick = null; // {id, cx, cy, dx, dy}
    this.canvas = canvas;
    this.onPause = null;
    this.stickSize = 1;
    this.bind();
  }

  bind() {
    window.addEventListener('keydown', (e) => {
      const k = e.key.toLowerCase();
      this.keys.add(k);
      if (k === ' ' || k === 'shift') this.dash = true;
      if (k === 'f' || k === 'q') this.ultimate = true;
      if (k === 'escape' && this.onPause) this.onPause();
      if (['arrowup', 'arrowdown', 'arrowleft', 'arrowright', ' '].includes(k)) e.preventDefault();
    });
    window.addEventListener('keyup', (e) => {
      const k = e.key.toLowerCase();
      this.keys.delete(k);
      if (k === ' ' || k === 'shift') this.dash = false;
      if (k === 'f' || k === 'q') this.ultimate = false;
    });

    const rect = () => this.canvas.getBoundingClientRect();
    this.canvas.addEventListener('touchstart', (e) => {
      e.preventDefault();
      const r = rect();
      for (const touch of e.changedTouches) {
        const x = touch.clientX - r.left;
        const y = touch.clientY - r.top;
        if (x < r.width * 0.55 && !this.stick) {
          this.stick = { id: touch.identifier, cx: x, cy: y, dx: 0, dy: 0 };
        }
      }
    }, { passive: false });
    this.canvas.addEventListener('touchmove', (e) => {
      e.preventDefault();
      if (!this.stick) return;
      const r = rect();
      for (const touch of e.changedTouches) {
        if (touch.identifier !== this.stick.id) continue;
        const x = touch.clientX - r.left;
        const y = touch.clientY - r.top;
        let dx = x - this.stick.cx;
        let dy = y - this.stick.cy;
        const dist = Math.hypot(dx, dy);
        const max = 60 * this.stickSize;
        if (dist > max) { dx = (dx / dist) * max; dy = (dy / dist) * max; }
        this.stick.dx = dx / max;
        this.stick.dy = dy / max;
      }
    }, { passive: false });
    const endTouch = (e) => {
      for (const touch of e.changedTouches) {
        if (this.stick && touch.identifier === this.stick.id) this.stick = null;
      }
    };
    this.canvas.addEventListener('touchend', endTouch);
    this.canvas.addEventListener('touchcancel', endTouch);
  }

  poll() {
    let x = 0, y = 0;
    const k = this.keys;
    if (k.has('a') || k.has('arrowleft')) x -= 1;
    if (k.has('d') || k.has('arrowright')) x += 1;
    if (k.has('w') || k.has('arrowup')) y -= 1;
    if (k.has('s') || k.has('arrowdown')) y += 1;
    if (this.stick) {
      const dead = 0.12;
      if (Math.abs(this.stick.dx) > dead) x = this.stick.dx;
      if (Math.abs(this.stick.dy) > dead) y = this.stick.dy;
    }
    const len = Math.hypot(x, y);
    if (len > 1) { x /= len; y /= len; }
    return { moveX: x, moveY: y, dash: this.dash, ultimate: this.ultimate };
  }

  drawStick(ctx) {
    if (!this.stick) return;
    const r = this.canvas.getBoundingClientRect();
    const scaleX = this.canvas.width / r.width;
    const scaleY = this.canvas.height / r.height;
    const cx = this.stick.cx * scaleX;
    const cy = this.stick.cy * scaleY;
    const max = 60 * this.stickSize * scaleX;
    ctx.strokeStyle = 'rgba(94,230,230,0.7)';
    ctx.lineWidth = 3;
    ctx.beginPath(); ctx.arc(cx, cy, max, 0, Math.PI * 2); ctx.stroke();
    ctx.fillStyle = 'rgba(246,196,83,0.85)';
    ctx.beginPath(); ctx.arc(cx + this.stick.dx * max, cy + this.stick.dy * max, 20 * scaleX, 0, Math.PI * 2); ctx.fill();
  }
}
