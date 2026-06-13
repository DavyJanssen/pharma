import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { StockItem, StockItemCreate, StockItemUpdate } from '../models/stock-item.model';

@Injectable({ providedIn: 'root' })
export class StockItemService {
  private readonly baseUrl = '/api/stockitems';

  constructor(private readonly http: HttpClient) {}

  getAll(): Observable<StockItem[]> {
    return this.http.get<StockItem[]>(this.baseUrl);
  }

  getById(id: number): Observable<StockItem> {
    return this.http.get<StockItem>(`${this.baseUrl}/${id}`);
  }

  create(item: StockItemCreate): Observable<StockItem> {
    return this.http.post<StockItem>(this.baseUrl, item);
  }

  update(id: number, item: StockItemUpdate): Observable<StockItem> {
    return this.http.put<StockItem>(`${this.baseUrl}/${id}`, item);
  }

  delete(id: number): Observable<void> {
    return this.http.delete<void>(`${this.baseUrl}/${id}`);
  }
}
