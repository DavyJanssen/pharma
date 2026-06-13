export interface StockItem {
  id: number;
  batchId: number;
  batchNumber: string;
  productBrandName: string;
  serialNumber: string | null;
  quantity: number;
  status: string;
  updatedAt: string;
}

export interface StockItemCreate {
  batchId: number;
  serialNumber: string | null;
  quantity: number;
  status: string;
}

export type StockItemUpdate = StockItemCreate;

export const STOCK_ITEM_STATUSES = [
  'In Stock',
  'Dispensed',
  'Expired',
  'Damaged'
] as const;
