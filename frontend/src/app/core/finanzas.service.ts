import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';

import { API_URL } from './api.config';
import { Movimiento, NuevoMovimiento, ResumenMensual } from './models';

@Injectable({ providedIn: 'root' })
export class FinanzasService {
  private readonly http = inject(HttpClient);
  private readonly api = inject(API_URL);

  listarMovimientos(anio: number, mes: number): Observable<Movimiento[]> {
    const params = new HttpParams().set('anio', anio).set('mes', mes);
    return this.http.get<Movimiento[]>(`${this.api}/movimientos`, { params });
  }

  crearMovimiento(movimiento: NuevoMovimiento): Observable<Movimiento> {
    return this.http.post<Movimiento>(`${this.api}/movimientos`, movimiento);
  }

  eliminarMovimiento(id: string): Observable<void> {
    return this.http.delete<void>(`${this.api}/movimientos/${id}`);
  }

  obtenerResumen(anio: number, mes: number): Observable<ResumenMensual> {
    return this.http.get<ResumenMensual>(`${this.api}/resumen/${anio}/${mes}`);
  }
}
