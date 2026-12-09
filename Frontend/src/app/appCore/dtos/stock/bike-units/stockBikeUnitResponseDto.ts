export interface StockBikeUnitResponseDto {
    id: number;
    bikeModelId: number;
    serialNumber: string;
    locationId: number;
    status: string;
    createdAt: Date;
    updatedAt: Date;
}
