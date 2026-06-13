export interface Batch {
  id: number;
  productId: number;
  productBrandName: string;
  batchNumber: string;
  expiryDate: string;
  createdAt: string;
}

export interface BatchCreate {
  productId: number;
  batchNumber: string;
  expiryDate: string;
}

export type BatchUpdate = BatchCreate;
