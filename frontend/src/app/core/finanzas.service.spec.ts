import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';

import { FinanzasService } from './finanzas.service';

describe('FinanzasService', () => {
  let service: FinanzasService;
  let http: HttpTestingController;

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [provideHttpClient(), provideHttpClientTesting()],
    });
    service = TestBed.inject(FinanzasService);
    http = TestBed.inject(HttpTestingController);
  });

  afterEach(() => http.verify());

  it('pide el resumen del mes a la API', () => {
    service.obtenerResumen(2026, 12).subscribe();
    const req = http.expectOne('http://localhost:5080/api/resumen/2026/12');
    expect(req.request.method).toBe('GET');
    req.flush({});
  });

  it('lista movimientos con año y mes como parámetros', () => {
    service.listarMovimientos(2026, 12).subscribe();
    const req = http.expectOne((r) => r.url.endsWith('/movimientos'));
    expect(req.request.params.get('anio')).toBe('2026');
    expect(req.request.params.get('mes')).toBe('12');
    req.flush([]);
  });
});
