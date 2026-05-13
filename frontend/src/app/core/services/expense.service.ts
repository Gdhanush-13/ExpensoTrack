import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';

export interface Expense { id: number; title: string; amount: number; categoryName: string; categoryId: number; userName: string; userId: number; status: string; submittedAt: string; approvedAt?: string; receiptUrl?: string; description?: string; }
export interface CreateExpense { title: string; amount: number; categoryId: number; description?: string; }

@Injectable({ providedIn: 'root' })
export class ExpenseService {
  private url = `${environment.apiUrl}/expenses`;

  constructor(private http: HttpClient) {}

  getAll(): Observable<Expense[]> { return this.http.get<Expense[]>(this.url); }
  getMy(): Observable<Expense[]> { return this.http.get<Expense[]>(`${this.url}/my`); }
  getById(id: number): Observable<Expense> { return this.http.get<Expense>(`${this.url}/${id}`); }
  create(e: CreateExpense): Observable<Expense> { return this.http.post<Expense>(this.url, e); }
  update(id: number, e: CreateExpense): Observable<Expense> { return this.http.put<Expense>(`${this.url}/${id}`, e); }
  delete(id: number): Observable<void> { return this.http.delete<void>(`${this.url}/${id}`); }
  approve(id: number, comments?: string): Observable<any> { return this.http.post(`${this.url}/${id}/approve`, { comments }); }
  reject(id: number, comments?: string): Observable<any> { return this.http.post(`${this.url}/${id}/reject`, { comments }); }
}
