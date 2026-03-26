## Parking Lot System (Level 1) – Instructions

1. **Classes to Implement:**
    - `ParkingSpot`:  
      - Property: `isOccupied` (boolean)
    - `ParkingFloor`:  
      - Property: `spots` (list of `ParkingSpot`)
    - `ParkingLot`:  
      - Property: `floors` (list of `ParkingFloor`)

2. **Parking a Vehicle:**  
    - Loop through each floor and each spot.
    - Find the first free spot (`isOccupied == false`).
    - Mark it as occupied.

3. **Removing a Vehicle:**  
    - Mark the specific spot as free (`isOccupied = false`).

**Note:**  
- No vehicle types, spot types, tickets, pricing, or optimizations.
- Focus on clean, minimal structure and correct flow.

**Memory Trick:**  
> “Find first empty spot and fill it.”
