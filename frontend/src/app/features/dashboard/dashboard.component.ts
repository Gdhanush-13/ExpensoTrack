import { Component, OnInit, OnDestroy, ViewChild } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MatCardModule } from '@angular/material/card';
import { MatButtonModule } from '@angular/material/button';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatDatepickerModule } from '@angular/material/datepicker';
import { MatNativeDateModule } from '@angular/material/core';
import { MatInputModule } from '@angular/material/input';
import { NgApexchartsModule, ChartComponent } from 'ng-apexcharts';
import { DashboardService } from '../../core/services/dashboard.service';
import { interval, Subject, takeUntil } from 'rxjs';

@Component({
  selector: 'app-dashboard',
  standalone: true,
  imports: [CommonModule, MatCardModule, MatButtonModule, MatFormFieldModule, MatDatepickerModule, MatNativeDateModule, MatInputModule, NgApexchartsModule],
  template: `
    <h1>Analytics Dashboard</h1>
    <div class="card-grid">
      <mat-card class="chart-container">
        <mat-card-header><mat-card-title>Monthly Expense Trend</mat-card-title></mat-card-header>
        <mat-card-content>
          <apx-chart #monthlyChart [series]="monthlyTrendSeries" [chart]="lineChartOptions" [xaxis]="monthlyXaxis" [title]="{text:''}" [stroke]="{curve:'smooth',width:3}"></apx-chart>
        </mat-card-content>
      </mat-card>

      <mat-card class="chart-container">
        <mat-card-header><mat-card-title>Department Breakdown</mat-card-title></mat-card-header>
        <mat-card-content>
          <apx-chart [series]="deptSeries" [chart]="donutChartOptions" [labels]="deptLabels"></apx-chart>
        </mat-card-content>
      </mat-card>

      <mat-card class="chart-container">
        <mat-card-header><mat-card-title>Expense Status Distribution</mat-card-title></mat-card-header>
        <mat-card-content>
          <apx-chart [series]="statusSeries" [chart]="barChartOptions" [xaxis]="statusXaxis" [plotOptions]="barPlotOptions"></apx-chart>
        </mat-card-content>
      </mat-card>

      <mat-card class="chart-container">
        <mat-card-header><mat-card-title>Top 5 Spenders</mat-card-title></mat-card-header>
        <mat-card-content>
          <apx-chart [series]="topSpenderSeries" [chart]="hBarChartOptions" [xaxis]="{categories:topSpenderNames}" [plotOptions]="barPlotOptions"></apx-chart>
        </mat-card-content>
      </mat-card>

      <mat-card class="chart-container" style="grid-column: span 2">
        <mat-card-header><mat-card-title>Budget vs Actual by Department</mat-card-title></mat-card-header>
        <mat-card-content>
          <apx-chart [series]="budgetVsActualSeries" [chart]="groupedBarOptions" [xaxis]="budgetXaxis" [plotOptions]="barPlotOptions"></apx-chart>
        </mat-card-content>
      </mat-card>

      <mat-card class="chart-container" style="grid-column: span 2">
        <mat-card-header><mat-card-title>Daily Spend Heatmap</mat-card-title></mat-card-header>
        <mat-card-content>
          <apx-chart [series]="heatmapSeries" [chart]="heatmapOptions" [dataLabels]="{enabled:false}"></apx-chart>
        </mat-card-content>
      </mat-card>
    </div>
  `,
  styles: [`.card-grid { display: grid; grid-template-columns: repeat(2, 1fr); gap: 24px; } h1 { margin-bottom: 16px; }`]
})
export class DashboardComponent implements OnInit, OnDestroy {
  @ViewChild('monthlyChart') monthlyChart!: ChartComponent;
  private destroy$ = new Subject<void>();

  // Chart configs
  lineChartOptions: any = { type: 'line', height: 300, toolbar: { tools: { download: true } } };
  donutChartOptions: any = { type: 'donut', height: 300 };
  barChartOptions: any = { type: 'bar', height: 300 };
  hBarChartOptions: any = { type: 'bar', height: 300 };
  groupedBarOptions: any = { type: 'bar', height: 350, toolbar: { tools: { download: true } } };
  heatmapOptions: any = { type: 'heatmap', height: 250 };
  barPlotOptions: any = { bar: { horizontal: false, borderRadius: 4 } };

  // Data
  monthlyTrendSeries: any[] = [{ name: 'Total', data: [] }];
  monthlyXaxis: any = { categories: [] };
  deptSeries: number[] = [];
  deptLabels: string[] = [];
  statusSeries: any[] = [{ name: 'Count', data: [0, 0, 0] }];
  statusXaxis: any = { categories: ['Pending', 'Approved', 'Rejected'] };
  topSpenderSeries: any[] = [{ name: 'Amount', data: [] }];
  topSpenderNames: string[] = [];
  budgetVsActualSeries: any[] = [];
  budgetXaxis: any = { categories: [] };
  heatmapSeries: any[] = [];

  constructor(private dashboardService: DashboardService) {}

  ngOnInit() {
    this.loadAll();
    interval(30000).pipe(takeUntil(this.destroy$)).subscribe(() => this.loadAll());
  }

  ngOnDestroy() { this.destroy$.next(); this.destroy$.complete(); }

  loadAll() {
    this.dashboardService.getMonthlyTrends().subscribe(data => {
      this.monthlyTrendSeries = [{ name: 'Total', data: data.map((d: any) => d.totalAmount) }, { name: 'Approved', data: data.map((d: any) => d.approvedAmount) }];
      this.monthlyXaxis = { categories: data.map((d: any) => d.monthName) };
    });

    this.dashboardService.getDepartmentSummary().subscribe(data => {
      this.deptSeries = data.map((d: any) => d.totalAmount);
      this.deptLabels = data.map((d: any) => d.departmentName);

      const pending = data.reduce((s: number, d: any) => s + d.pendingAmount, 0);
      const approved = data.reduce((s: number, d: any) => s + d.approvedAmount, 0);
      const rejected = data.reduce((s: number, d: any) => s + (d.totalAmount - d.pendingAmount - d.approvedAmount), 0);
      this.statusSeries = [{ name: 'Amount', data: [pending, approved, rejected] }];

      this.budgetVsActualSeries = [
        { name: 'Budget', data: data.map((d: any) => d.budgetLimit) },
        { name: 'Actual', data: data.map((d: any) => d.totalAmount) }
      ];
      this.budgetXaxis = { categories: data.map((d: any) => d.departmentName) };
    });

    this.dashboardService.getTopSpenders(5).subscribe(data => {
      this.topSpenderSeries = [{ name: 'Spent', data: data.map((d: any) => d.totalSpent) }];
      this.topSpenderNames = data.map((d: any) => d.fullName);
      this.hBarChartOptions = { ...this.hBarChartOptions };
    });

    // Heatmap: generate sample category data
    const cats = ['Travel', 'Office', 'Software', 'Training', 'Meals'];
    this.heatmapSeries = cats.map(c => ({
      name: c, data: Array.from({ length: 12 }, (_, i) => ({ x: ['Jan','Feb','Mar','Apr','May','Jun','Jul','Aug','Sep','Oct','Nov','Dec'][i], y: Math.floor(Math.random() * 5000) }))
    }));
  }
}
