export interface Product {
  id: number;
  producerId: number | null;
  producerName: string | null;
  cnkCode: string;
  gtinCode: string | null;
  brandName: string;
  dosage: string | null;
  packSize: number;
  isSerialized: boolean;
  createdAt: string;
}

export interface ProductCreate {
  producerId?: number | null;
  cnkCode: string;
  gtinCode: string | null;
  brandName: string;
  dosage: string | null;
  packSize: number;
  isSerialized: boolean;
}

export type ProductUpdate = ProductCreate;
