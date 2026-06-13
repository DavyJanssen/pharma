import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Product, ProductCreate } from '../../models/product.model';
import { ProductService } from '../../services/product.service';

@Component({
  selector: 'app-products',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './products.component.html',
  styleUrl: './products.component.css'
})
export class ProductsComponent implements OnInit {
  products: Product[] = [];
  loading = false;
  saving = false;
  error = '';
  editingId: number | null = null;
  showForm = false;

  form: ProductCreate = this.emptyForm();

  constructor(private readonly productService: ProductService) {}

  ngOnInit(): void {
    this.loadProducts();
  }

  loadProducts(): void {
    this.loading = true;
    this.error = '';
    this.productService.getAll().subscribe({
      next: (products) => {
        this.products = products;
        this.loading = false;
      },
      error: () => {
        this.error = 'Kon producten niet laden.';
        this.loading = false;
      }
    });
  }

  startCreate(): void {
    this.editingId = null;
    this.showForm = true;
    this.form = this.emptyForm();
    this.error = '';
  }

  startEdit(product: Product): void {
    this.editingId = product.id;
    this.showForm = true;
    this.form = {
      cnkCode: product.cnkCode,
      gtinCode: product.gtinCode,
      brandName: product.brandName,
      dosage: product.dosage,
      packSize: product.packSize,
      isSerialized: product.isSerialized
    };
    this.error = '';
  }

  cancelEdit(): void {
    this.editingId = null;
    this.showForm = false;
    this.form = this.emptyForm();
    this.error = '';
  }

  save(): void {
    this.saving = true;
    this.error = '';

    const payload: ProductCreate = {
      ...this.form,
      cnkCode: this.form.cnkCode.trim(),
      brandName: this.form.brandName.trim(),
      dosage: this.form.dosage?.trim() || null,
      gtinCode: this.form.gtinCode?.trim() || null
    };

    const request$ = this.editingId
      ? this.productService.update(this.editingId, payload)
      : this.productService.create(payload);

    request$.subscribe({
      next: () => {
        this.saving = false;
        this.cancelEdit();
        this.loadProducts();
      },
      error: (err) => {
        this.saving = false;
        this.error = err.error ?? 'Opslaan mislukt.';
      }
    });
  }

  delete(product: Product): void {
    if (!confirm(`Product "${product.brandName}" verwijderen?`)) {
      return;
    }

    this.productService.delete(product.id).subscribe({
      next: () => this.loadProducts(),
      error: () => {
        this.error = 'Verwijderen mislukt.';
      }
    });
  }

  private emptyForm(): ProductCreate {
    return {
      cnkCode: '',
      gtinCode: null,
      brandName: '',
      dosage: null,
      packSize: 1,
      isSerialized: false
    };
  }
}
