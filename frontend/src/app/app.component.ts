import { Component } from '@angular/core';
import { RouteService } from './app.service';

@Component({
  selector: 'app-root',
  templateUrl: './app.component.html',
  providers: [RouteService]
})
export class AppComponent {
  inputA = '';
  inputB = '';
  result: any = null;
  loading = false;
  error = '';

  constructor(private svc: RouteService) { }

  async calculate() {
    this.result = null;
    this.error = '';
    this.loading = true;
    try {
      const res = await this.svc.distanceBearing(this.inputA, this.inputB);
      // compute nautical miles and formatted display values
      const km = Number(res?.distanceKm ?? 0);
      const nm = km * 0.539956803;
      res.displayDistanceNm = nm.toFixed(1);
      res.displayDistanceKm = km.toFixed(1);
      // display bearing as integer without decimals
      res.displayBearing = Math.round(Number(res?.bearingDeg ?? 0));
      this.result = res;
    } catch (err: any) {
      console.error(err);
      this.error = err?.message || 'Request failed';
    }
    this.loading = false;
  }
}
