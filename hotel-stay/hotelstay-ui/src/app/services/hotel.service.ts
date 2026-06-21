import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { HotelRoom } from '../models/hotel-room';

@Injectable({
  providedIn: 'root'
})
export class HotelService {

  api = 'http://localhost:5097';

  constructor(private http: HttpClient) {}

  search(
    destination: string,
    checkIn: string,
    checkOut: string
  ): Observable<HotelRoom[]> {
    return this.http.get<HotelRoom[]>(
      `${this.api}/hotels/search?destination=${destination}&checkIn=${checkIn}&checkOut=${checkOut}`
    );
  }

  reserve(payload: any) {
    return this.http.post(`${this.api}/hotels/reserve`, payload);
  }
}