import { InjectionToken } from '@angular/core';

/** URL base de la API .NET. Cámbiala si corres la API en otro puerto. */
export const API_URL = new InjectionToken<string>('API_URL', {
  providedIn: 'root',
  factory: () => 'http://localhost:5080/api',
});
