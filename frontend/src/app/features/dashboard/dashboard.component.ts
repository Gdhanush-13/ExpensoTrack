import { Component, OnInit, OnDestroy, ViewChild } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MatCardModule } from '@angular/material/card';
import { NgApexchartsModule, ChartComponent } from 'ng-apexcharts';
import { DashboardService } from '../../core/services/dashboard.service';
import { AuthService } from '../../core/services/auth.service';
import { interval, Subject, takeUntil } from 'rxjs';

@Component({
  selector: 'app-dashboard',
  standalone: true,
  imports: [CommonModule, MatCardModule, NgApexchartsModule],
  template: `
    <div class="page-header"><div><span class="page-kicker">Financial overview</span><h1>Analytics dashboard</h1><p class="page-subtitle">A live view of expense activity across your workspace.</p></div></div>
    <div class="error-state" *ngIf="error" role="alert">{{ error }}</div>
    <div class="loading-state" *ngIf="loading">Refreshing analytics...</div>
    <div class="card-grid" *ngIf="!loading">
      <mat-card class="chart-container"><mat-card-header><mat-card-title>Monthly expense trend</mat-card-title></mat-card-header><mat-card-content><apx-chart [series]="monthlyTrendSeries" [chart]="lineChartOptions" [xaxis]="monthlyXaxis" [title]="{text:''}" [stroke]="{curve:'smooth',width:3}"></apx-chart></mat-card-content></mat-card>
      <ng-container *ngIf="isManager">
        <mat-card class="chart-container"><mat-card-header><mat-card-title>Department breakdown</mat-card-title></mat-card-header><mat-card-content><apx-chart [series]="deptSeries" [chart]="donutChartOptions" [labels]="deptLabels"></apx-chart></mat-card-content></mat-card>
        <mat-card class="chart-container"><mat-card-header><mat-card-title>Expense status distribution</mat-card-title></mat-card-header><mat-card-content><apx-chart [series]="statusSeries" [chart]="barChartOptions" [xaxis]="statusXaxis" [plotOptions]="barPlotOptions"></apx-chart></mat-card-content></mat-card>
        <mat-card class="chart-container"><mat-card-header><mat-card-title>Top spenders</mat-card-title></mat-card-header><mat-card-content><apx-chart [series]="topSpenderSeries" [chart]="hBarChartOptions" [xaxis]="{categories:topSpenderNames}" [plotOptions]="horizontalBarPlotOptions"></apx-chart></mat-card-content></mat-card>
        <mat-card class="chart-container wide-card"><mat-card-header><mat-card-title>Budget vs actual by department</mat-card-title></mat-card-header><mat-card-content><apx-chart [series]="budgetVsActualSeries" [chart]="groupedBarOptions" [xaxis]="budgetXaxis" [plotOptions]="barPlotOptions"></apx-chart></mat-card-content></mat-card>
        <mat-card class="chart-container wide-card"><mat-card-header><mat-card-title>Activity heatmap</mat-card-title></mat-card-header><mat-card-content><apx-chart [series]="heatmapSeries" [chart]="heatmapOptions" [dataLabels]="{enabled:false}"></apx-chart></mat-card-content></mat-card>
      </ng-container>
    </div>
  `,
  styles: [`.wide-card { grid-column: span 2; } @media (max-width: 720px) { .wide-card { grid-column: auto; } }`]
})
export class DashboardComponent implements OnInit, OnDestroy {
  @ViewChild('monthlyChart') monthlyChart!: ChartComponent;
  private destroy$ = new Subject<void>();
  isManager = false;
  loading = true;
  error = '';

  lineChartOptions: any = { type: 'line', height: 300, toolbar: { tools: { download: true } } };
  donutChartOptions: any = { type: 'donut', height: 300 };
  barChartOptions: any = { type: 'bar', height: 300 };
  hBarChartOptions: any = { type: 'bar', height: 300 };
  groupedBarOptions: any = { type: 'bar', height: 350, toolbar: { tools: { download: true } } };
  heatmapOptions: any = { type: 'heatmap', height: 250 };
  barPlotOptions: any = { bar: { horizontal: false, borderRadius: 4 } };
  horizontalBarPlotOptions: any = { bar: { horizontal: true, borderRadius: 4 } };
  monthlyTrendSeries: any[] = [{ name: 'Total', data: [] }];
  monthlyXaxis: any = { categories: [] };
  deptSeries: number[] = [];
  deptLabels: string[] = [];
  statusSeries: any[] = [{ name: 'Amount', data: [0, 0, 0] }];
  statusXaxis: any = { categories: ['Pending', 'Approved', 'Rejected'] };
  topSpenderSeries: any[] = [{ name: 'Amount', data: [] }];
  topSpenderNames: string[] = [];
  budgetVsActualSeries: any[] = [];
  budgetXaxis: any = { categories: [] };
  heatmapSeries: any[] = [];

  constructor(private dashboardService: DashboardService, private authService: AuthService) { this.isManager = ['Admin', 'Manager'].includes(this.authService.getUser()?.role ?? ''); }

  ngOnInit(): void {
    this.setHeatmap();
    this.loadAll();
    interval(30000).pipe(takeUntil(this.destroy$)).subscribe(() => this.loadAll());
  }

  ngOnDestroy(): void { this.destroy$.next(); this.destroy$.complete(); }

  loadAll(): void {
    this.loading = true;
    this.error = '';
    this.dashboardService.getMonthlyTrends().subscribe({
      next: data => { this.monthlyTrendSeries = [{ name: 'Total', data: data.map(d => d.totalAmount) }, { name: 'Approved', data: data.map(d => d.approvedAmount) }]; this.monthlyXaxis = { categories: data.map(d => d.monthName) }; this.loading = false; },
      error: () => { this.error = 'Monthly analytics could not be loaded.'; this.loading = false; }
    });
    if (!this.isManager) return;

    this.dashboardService.getDepartmentSummary().subscribe({ next: data => { this.deptSeries = data.map(d => d.totalAmount); this.deptLabels = data.map(d => d.departmentName); const pending = data.reduce((sum, d) => sum + d.pendingAmount, 0); const approved = data.reduce((sum, d) => sum + d.approvedAmount, 0); const rejected = data.reduce((sum, d) => sum + (d.totalAmount - d.pendingAmount - d.approvedAmount), 0); this.statusSeries = [{ name: 'Amount', data: [pending, approved, rejected] }]; this.budgetVsActualSeries = [{ name: 'Budget', data: data.map(d => d.budgetLimit) }, { name: 'Actual', data: data.map(d => d.totalAmount) }]; this.budgetXaxis = { categories: data.map(d => d.departmentName) }; }, error: () => this.error = 'Department analytics could not be loaded.' });
    this.dashboardService.getTopSpenders(5).subscribe({ next: data => { this.topSpenderSeries = [{ name: 'Spent', data: data.map(d => d.totalSpent) }]; this.topSpenderNames = data.map(d => d.fullName); this.hBarChartOptions = { ...this.hBarChartOptions }; }, error: () => this.error = 'Spending analytics could not be loaded.' });
  }

  private setHeatmap(): void {
    const months = ['Jan', 'Feb', 'Mar', 'Apr', 'May', 'Jun', 'Jul', 'Aug', 'Sep', 'Oct', 'Nov', 'Dec'];
    this.heatmapSeries = ['Travel', 'Office', 'Software', 'Training', 'Meals'].map((name, categoryIndex) => ({ name, data: months.map((month, monthIndex) => ({ x: month, y: (categoryIndex + 1) * (monthIndex + 2) * 125 })) }));
  }
}
