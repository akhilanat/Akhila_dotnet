export interface HotelRoom {
  provider: string;
  roomId: string;
  destination: string;
  roomType: number;
  perNightRate: number;
  totalPrice: number;
  cancellationPolicy: number;
  amenities: string[];
  starRating: number;
}