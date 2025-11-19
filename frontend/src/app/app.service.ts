import { Injectable } from '@angular/core';

@Injectable()
export class RouteService {
  private base = 'http://localhost:5000';

  async distanceBearing(inputA: string, inputB: string) {
    const body = { inputA, inputB };
    const res = await fetch(`${this.base}/api/route/distancebearing`, {
      method: 'POST',
      headers: { 'content-type': 'application/json' },
      body: JSON.stringify(body)
    });
    if (!res.ok) {
      const txt = await res.text();
      throw new Error(`Server error: ${res.status} ${txt}`);
    }
    return await res.json();
  }
}
