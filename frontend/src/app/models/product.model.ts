export interface Product {
  id: number;
  cnkCode: string;
  gtinCode: string | null;
  brandName: string;
  dosage: string | null;
  packSize: number;
  isSerialized: boolean;
  createdAt: string;
}

export interface ProductCreate {
  cnkCode: string;
  gtinCode: string | null;
  brandName: string;
  dosage: string | null;
  packSize: number;
  isSerialized: boolean;
}

export type ProductUpdate = ProductCreate;
