
import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

export interface CreateChallengeRequest {
  name: string;
  description: string | null;
  startDate: string;
  durationDays: number;
  habitsToFollow: number[];
  habitsToAvoid: number[];
}

export interface ChallengeResponse {
  Id: number;
  name: string;
  description: string | null;
  startDate: string;
  durationDays: number;
  endDate: string;
  createdAt: string;
}

@Injectable({
  providedIn: 'root'
})

export class ChallengeService {

  private http = inject(HttpClient);

  private apiUrl = 'http://localhost:5180/api/challenges';

  createChallenge(newChallenge: CreateChallengeRequest): Observable<ChallengeResponse> {
    return this.http.post<ChallengeResponse>(
      this.apiUrl,
      newChallenge
    );
  }
}