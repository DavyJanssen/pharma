import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { Batch, BatchCreate, BatchUpdate } from '../models/batch.model';

@Injectable({ providedIn: 'root' })
export class BatchService {
  private readonly baseUrl = '/api/batches';

  constructor(private readonly http: HttpClient) {}

  getAll(): Observable<Batch[]> {
    return this.http.get<Batch[]>(this.baseUrl);
  }

  getById(id: number): Observable<Batch> {
    return this.http.get<Batch>(`${this.baseUrl}/${id}`);
  }

  create(batch: BatchCreate): Observable<Batch> {
    return this.http.post<Batch>(this.baseUrl, batch);
  }

  update(id: number, batch: BatchUpdate): Observable<Batch> {
    return this.http.put<Batch>(`${this.baseUrl}/${id}`, batch);
  }

  delete(id: number): Observable<void> {
    return this.http.delete<void>(`${this.baseUrl}/${id}`);
  }
}
