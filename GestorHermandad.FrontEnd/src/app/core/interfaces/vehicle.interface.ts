export interface Vehicle {
  vehicleId: number;
  matricula: string;
  tipo: string;
  trailerId?: number | null;
  trailerMatricula?: string;
  imageUrl?: string | null;   
  thumbnailUrl?: string | null;
}
