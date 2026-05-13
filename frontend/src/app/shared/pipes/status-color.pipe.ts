import { Pipe, PipeTransform } from '@angular/core';

@Pipe({ name: 'statusColor', standalone: true })
export class StatusColorPipe implements PipeTransform {
  transform(status: string): string {
    switch (status) {
      case 'Approved': return 'primary';
      case 'Rejected': return 'warn';
      case 'Pending': return 'accent';
      default: return '';
    }
  }
}
