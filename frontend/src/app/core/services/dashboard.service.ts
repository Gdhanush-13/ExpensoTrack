import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';

@Injectable({ providedIn: 'root' })
export class DashboardService {
  private url = `${environment.apiUrl}/dashboard`;

  constructor(private http: HttpClient) {}

  getDepartmentSummary(startDate?: string, endDate?: string): Observable<any[]> {
    let params = new HttpParams();
    if (startDate) params = params.set('startDate', startDate);
    if (endDate) params = params.set('endDate', endDate);
    return this.http.get<any[]>(`${this.url}/department-summary`, { params });
  }

  getMonthlyTrends(year?: number): Observable<any[]> {
    let params = new HttpParams();
    if (year) params = params.set('year', year.toString());
    return this.http.get<any[]>(`${this.url}/monthly-trends`, { params });
  }

  getPendingApprovals(managerId: number): Observable<any[]> {
    return this.http.get<any[]>(`${this.url}/pending-approvals/${managerId}`);
  }

  getTopSpenders(count: number = 5, startDate?: string, endDate?: string): Observable<any[]> {
    let params = new HttpParams().set('count', count.toString());
    if (startDate) params = params.set('startDate', startDate);
    if (endDate) params = params.set('endDate', endDate);
    return this.http.get<any[]>(`${this.url}/top-spenders`, { params });
  }
}
