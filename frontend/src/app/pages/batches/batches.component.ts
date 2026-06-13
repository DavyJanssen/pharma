import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Batch, BatchCreate } from '../../models/batch.model';
import { Product } from '../../models/product.model';
import { BatchService } from '../../services/batch.service';
import { ProductService } from '../../services/product.service';

@Component({
  selector: 'app-batches',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './batches.component.html',
  styleUrl: './batches.component.css'
})
export class BatchesComponent implements OnInit {
  batches: Batch[] = [];
  products: Product[] = [];
  loading = false;
  saving = false;
  error = '';
  editingId: number | null = null;
  showForm = false;

  form: BatchCreate = this.emptyForm();

  constructor(
    private readonly batchService: BatchService,
    private readonly productService: ProductService
  ) {}

  ngOnInit(): void {
    this.loadData();
  }

  loadData(): void {
    this.loading = true;
    this.error = '';

    this.productService.getAll().subscribe({
      next: (products) => {
        this.products = products;
        this.batchService.getAll().subscribe({
          next: (batches) => {
            this.batches = batches;
            this.loading = false;
          },
          error: () => {
            this.error = 'Kon batches niet laden.';
            this.loading = false;
          }
        });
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

  startEdit(batch: Batch): void {
    this.editingId = batch.id;
    this.showForm = true;
    this.form = {
      productId: batch.productId,
      batchNumber: batch.batchNumber,
      expiryDate: batch.expiryDate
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

    const payload: BatchCreate = {
      productId: Number(this.form.productId),
      batchNumber: this.form.batchNumber.trim(),
      expiryDate: this.form.expiryDate
    };

    const request$ = this.editingId
      ? this.batchService.update(this.editingId, payload)
      : this.batchService.create(payload);

    request$.subscribe({
      next: () => {
        this.saving = false;
        this.cancelEdit();
        this.loadData();
      },
      error: (err) => {
        this.saving = false;
        this.error = err.error ?? 'Opslaan mislukt.';
      }
    });
  }

  delete(batch: Batch): void {
    if (!confirm(`Batch "${batch.batchNumber}" verwijderen?`)) {
      return;
    }

    this.batchService.delete(batch.id).subscribe({
      next: () => this.loadData(),
      error: () => {
        this.error = 'Verwijderen mislukt.';
      }
    });
  }

  private emptyForm(): BatchCreate {
    return {
      productId: 0,
      batchNumber: '',
      expiryDate: ''
    };
  }
}
