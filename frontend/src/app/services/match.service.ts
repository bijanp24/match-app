import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { ApiService } from './api.service';
import { Match, CreateMatchDto, UpdateMatchDto } from '../models/match.model';

@Injectable({
  providedIn: 'root'
})
export class MatchService {
  private endpoint = 'api/matches';

  constructor(private apiService: ApiService) {}

  getAllMatches(): Observable<Match[]> {
    return this.apiService.get<Match[]>(this.endpoint);
  }

  getMatchById(id: string): Observable<Match> {
    return this.apiService.get<Match>(`${this.endpoint}/${id}`);
  }

  getMatchesByUserId(userId: string): Observable<Match[]> {
    return this.apiService.get<Match[]>(`${this.endpoint}/user/${userId}`);
  }

  createMatch(match: CreateMatchDto): Observable<Match> {
    return this.apiService.post<Match>(this.endpoint, match);
  }

  updateMatch(id: string, match: UpdateMatchDto): Observable<Match> {
    return this.apiService.put<Match>(`${this.endpoint}/${id}`, match);
  }

  deleteMatch(id: string): Observable<void> {
    return this.apiService.delete<void>(`${this.endpoint}/${id}`);
  }
}
