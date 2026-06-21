import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { HotelService } from '../../services/hotel.service';

@Component({
  selector: 'app-search',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './search.component.html'
})
export class SearchComponent {
  destination = '';
  checkIn = '';
  checkOut = '';
  rooms: any[] = [];

  constructor(private service: HotelService) {}

  search() {
    this.service.search(
      this.destination,
      this.checkIn,
      this.checkOut
    ).subscribe(data => {
      this.rooms = data;
    });
  }
}