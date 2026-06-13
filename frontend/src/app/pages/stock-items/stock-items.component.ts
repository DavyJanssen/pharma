import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Batch } from '../../models/batch.model';
import { STOCK_ITEM_STATUSES, StockItem, StockItemCreate } from '../../models/stock-item.model';
import { BatchService } from '../../services/batch.service';
import { StockItemService } from '../../services/stock-item.service';

@Component({
  selector: 'app-stock-items',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './stock-items.component.html',
  styleUrl: './stock-items.component.css'
})
export class StockItemsComponent implements OnInit {
  items: StockItem[] = [];
  batches: Batch[] = [];
  statuses = STOCK_ITEM_STATUSES;
  loading = false;
  saving = false;
  error = '';
  editingId: number | null = null;
  showForm = false;

  form: StockItemCreate = this.emptyForm();

  constructor(
    private readonly stockItemService: StockItemService,
    private readonly batchService: BatchService
  ) {}

  ngOnInit(): void {
    this.loadData();
  }

  loadData(): void {
    this.loading = true;
    this.error = '';

    this.batchService.getAll().subscribe({
      next: (batches) => {
        this.batches = batches;
        this.stockItemService.getAll().subscribe({
          next: (items) => {
            this.items = items;
            this.loading = false;
          },
          error: () => {
            this.error = 'Kon voorraad niet laden.';
            this.loading = false;
          }
        });
      },
      error: () => {
        this.error = 'Kon batches niet laden.';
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

  startEdit(item: StockItem): void {
    this.editingId = item.id;
    this.showForm = true;
    this.form = {
      batchId: item.batchId,
      serialNumber: item.serialNumber,
      quantity: item.quantity,
      status: item.status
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

    const payload: StockItemCreate = {
      batchId: Number(this.form.batchId),
      serialNumber: this.form.serialNumber?.trim() || null,
      quantity: Number(this.form.quantity),
      status: this.form.status
    };

    const request$ = this.editingId
      ? this.stockItemService.update(this.editingId, payload)
      : this.stockItemService.create(payload);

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

  delete(item: StockItem): void {
    const label = item.serialNumber ?? `bulk (${item.quantity})`;
    if (!confirm(`Voorraadregel "${label}" verwijderen?`)) {
      return;
    }

    this.stockItemService.delete(item.id).subscribe({
      next: () => this.loadData(),
      error: () => {
        this.error = 'Verwijderen mislukt.';
      }
    });
  }

  private emptyForm(): StockItemCreate {
    return {
      batchId: 0,
      serialNumber: null,
      quantity: 1,
      status: 'In Stock'
    };
  }
}
