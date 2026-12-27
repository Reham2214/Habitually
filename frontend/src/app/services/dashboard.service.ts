
import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

export interface RecentDay {
  date: string;
  dayNumber: number;
  evaluation: number | null;
}

export interface DashboardResponse {
  hasActiveChallenge: boolean;

  challengeName: string;
  currentDay: number;
  durationDays: number;
  daysRemaining: number;
  progressPercentage: number;

  totalHabits: number;
  totalDone: number;

  buildCompleted: number;
  buildTotal: number;

  avoidCompleted: number;
  avoidTotal: number;

  greenDays: number;
  yellowDays: number;
  redDays: number;
  greenStreak: number;

  recentDays: RecentDay[];
}

@Injectable({
  providedIn: 'root'
})
export class DashboardService {

  private http = inject(HttpClient);

  private apiUrl = 'http://localhost:5180/api/dashboard';

  getDashboard(): Observable<DashboardResponse> {
    return this.http.get<DashboardResponse>(this.apiUrl);
  }
}