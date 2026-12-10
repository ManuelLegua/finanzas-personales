import { CurrencyPipe, DatePipe, DecimalPipe } from '@angular/common';
import { Component, computed, inject, OnInit, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { forkJoin } from 'rxjs';

import { FinanzasService } from '../../core/finanzas.service';
import { Movimiento, ResumenMensual, TipoMovimiento } from '../../core/models';

const CATEGORIAS = ['Sueldo', 'Vivienda', 'Comida', 'Transporte', 'Servicios', 'Salud', 'Educación', 'Ocio', 'Otros'];

@Component({
  selector: 'app-panel',
  imports: [ReactiveFormsModule, CurrencyPipe, DatePipe, DecimalPipe],
  templateUrl: './panel.html',
  styleUrl: './panel.scss',
})
export class Panel implements OnInit {
  private readonly finanzas = inject(FinanzasService);
  private readonly fb = inject(FormBuilder);

  protected readonly categorias = CATEGORIAS;
  protected readonly periodo = signal(this.mesActual());
  protected readonly resumen = signal<ResumenMensual | null>(null);
  protected readonly movimientos = signal<Movimiento[]>([]);
  protected readonly cargando = signal(false);
  protected readonly error = signal<string | null>(null);

  protected readonly tituloMes = computed(() => {
    const { anio, mes } = this.periodo();
    return new Date(anio, mes - 1, 1);
  });

  protected readonly form = this.fb.nonNullable.group({
    tipo: ['Gasto' as TipoMovimiento, Validators.required],
    monto: [0, [Validators.required, Validators.min(0.01)]],
    categoria: ['Comida', Validators.required],
    descripcion: [''],
    fecha: [new Date().toISOString().slice(0, 10), Validators.required],
    esRecurrente: [false],
  });

  ngOnInit(): void {
    this.cargar();
  }

  protected cambiarMes(delta: number): void {
    const { anio, mes } = this.periodo();
    const fecha = new Date(anio, mes - 1 + delta, 1);
    this.periodo.set({ anio: fecha.getFullYear(), mes: fecha.getMonth() + 1 });
    this.cargar();
  }

  protected guardar(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }
    this.finanzas.crearMovimiento(this.form.getRawValue()).subscribe({
      next: () => {
        this.form.patchValue({ monto: 0, descripcion: '', esRecurrente: false });
        this.cargar();
      },
      error: () => this.error.set('No se pudo guardar el movimiento.'),
    });
  }

  protected eliminar(id: string): void {
    this.finanzas.eliminarMovimiento(id).subscribe({
      next: () => this.cargar(),
      error: () => this.error.set('No se pudo eliminar el movimiento.'),
    });
  }

  private cargar(): void {
    const { anio, mes } = this.periodo();
    this.cargando.set(true);
    this.error.set(null);

    forkJoin({
      resumen: this.finanzas.obtenerResumen(anio, mes),
      movimientos: this.finanzas.listarMovimientos(anio, mes),
    }).subscribe({
      next: ({ resumen, movimientos }) => {
        this.resumen.set(resumen);
        this.movimientos.set(movimientos);
        this.cargando.set(false);
      },
      error: () => {
        this.error.set('No se pudo conectar con la API. ¿Está corriendo en http://localhost:5080?');
        this.cargando.set(false);
      },
    });
  }

  private mesActual() {
    const hoy = new Date();
    return { anio: hoy.getFullYear(), mes: hoy.getMonth() + 1 };
  }
}
