# Rate Limiter - LLD Interview Problem

## Problem Statement
Design a Rate Limiter that controls how many requests a user can make within a given time window.

**Simple Version:** Allow/deny a request based on user ID and current time.

## Core Requirements (Phase 1 - Basic)
1. **Check Request**: Given `userId` and `currentTime`, determine if request is allowed
2. **Max Requests**: Configure max `N` requests per `T` seconds
3. **Return**: Allow or Deny

## API Design (Start Simple)
```
class RateLimiter:
    isAllowed(userId, currentTime) -> boolean
```

## Example Flow
- User can make 3 requests per 60 seconds
- Request 1 at t=0 → Allow
- Request 2 at t=10 → Allow
- Request 3 at t=20 → Allow
- Request 4 at t=30 → Deny (limit reached)
- Request 5 at t=65 → Allow (window reset)

## Approach (Pick One Algorithm)
- **Fixed Window**: Divide time into fixed buckets
- **Sliding Window**: Track actual request timestamps
- **Token Bucket**: Replenish tokens over time

## Implementation Steps
1. Choose algorithm
2. Store request data for each user
3. Implement allow/deny logic
4. Add simple test cases

## Complexity to Add Later
- Distributed systems (cache, databases)
- Cleanup old records
- Thread safety
- Multiple strategies/tiers


## Have to do later
- Advanced (9+/10):
- Implement Token Bucket algorithm as alternative
- Implement Fixed Window algorithm
- Add strategy pattern to switch algorithms
- Thread safety with mutex