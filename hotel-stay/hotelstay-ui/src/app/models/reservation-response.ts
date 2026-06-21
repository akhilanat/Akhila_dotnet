export interface ReservationResponse {
  referenceNumber: string;
  guestName: string;
  provider: string;
  totalPrice: number;
  cancellationPolicy: number;
}