export type TipoMovimiento = 'Ingreso' | 'Gasto';

export interface Movimiento {
  id: string;
  tipo: TipoMovimiento;
  monto: number;
  categoria: string;
  descripcion?: string | null;
  fecha: string; // yyyy-MM-dd
  esRecurrente: boolean;
}

export type NuevoMovimiento = Omit<Movimiento, 'id'>;

export interface GastoPorCategoria {
  categoria: string;
  total: number;
  porcentaje: number;
}

export interface ResumenMensual {
  anio: number;
  mes: number;
  totalIngresos: number;
  totalGastos: number;
  gastosRecurrentes: number;
  ahorroPosible: number;
  porcentajeAhorro: number;
  gastosPorCategoria: GastoPorCategoria[];
}
