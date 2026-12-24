
import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

export interface DailyHabitResponse {
  dailyHabitRecordId: number;
  challengeHabitId: number;
  habitId: number;
  habitName: string;
  habitType: number;
  status: number;
}

export interface DailyTrackingResponse {
  challengeId: number;
  challengeName: string;
  date: string;
  dayNumber: number;
  durationDays: number;
  isWithinChallenge: boolean;
  habits: DailyHabitResponse[];
  evaluation: number | null;
}

@Injectable({
  providedIn: 'root'
})
export class DailyTrackingService {

  private http = inject(HttpClient);

  private apiUrl = 'http://localhost:5180/api/dailytracking';

  // Get today's tracking
  getTodayTracking(): Observable<DailyTrackingResponse> {
    return this.http.get<DailyTrackingResponse>(
      `${this.apiUrl}/today`
    );
  }

  // Update individual habit status
  updateHabitStatus(id: number, status: number): Observable<void> {
    return this.http.put<void>(
      `${this.apiUrl}/habit/${id}`,
      { status }
    );
  }

  // Update overall day evaluation
  updateEvaluation(challengeId: number, evaluation: number): Observable<void> {
    return this.http.put<void>(
      `${this.apiUrl}/evaluation/${challengeId}`,
      { evaluation }
    );
  }
}