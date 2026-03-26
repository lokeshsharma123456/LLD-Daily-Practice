#include <bits/stdc++.h>
using namespace std;
class RateLimiter
{
private:
    int requestLimit;
    int timeLimit;
    unordered_map<int, list<int>> userRequestTime;

public:
    RateLimiter(int requestLimit, int timeLimit)
    {
        this->requestLimit = requestLimit;
        this->timeLimit = timeLimit;
    }
    bool isAllowed(int userID, int currentTime)
    {
        auto &userRequestTimeList = userRequestTime[userID];
        while (!userRequestTimeList.empty() && currentTime - userRequestTimeList.front() >= timeLimit)
        {
            userRequestTimeList.pop_front();
        }
        if (userRequestTimeList.size() < requestLimit)
        {
            userRequestTimeList.push_back(currentTime);
            return true;
        }
        return false;
    }
    bool hitRequest(int userID, int currentTime)
    {
        if (isAllowed(userID, currentTime))
        {
            cout << "Request allowed for user " << userID << " at time " << currentTime << endl;
            return true;
        }
        else
        {
            cout << "Request **denied** for user " << userID << " at time " << currentTime << endl;
            return false;
        }
    }
    int getRequestsRemaining(int userID, int currentTime)
    {
        auto &userRequestTimeList = userRequestTime[userID];
        while (!userRequestTimeList.empty() && currentTime - userRequestTimeList.front() >= timeLimit)
        {
            userRequestTimeList.pop_front();
        }
        return requestLimit - userRequestTimeList.size();
    }
    void cleanup(int currentTime)
    {
        for (auto &entry : userRequestTime)
        {
            auto &userRequestTimeList = entry.second;
            while (!userRequestTimeList.empty() && currentTime - userRequestTimeList.front() >= timeLimit)
            {
                userRequestTimeList.pop_front();
            }
        }
    }

    void displayStats(int userID, int currentTime) // Show metrics
    {
        auto &userRequestTimeList = userRequestTime[userID];
        while (!userRequestTimeList.empty() && currentTime - userRequestTimeList.front() >= timeLimit)
        {
            userRequestTimeList.pop_front();
        }
        cout << "User " << userID << " has made " << userRequestTimeList.size() << " requests in the last " << timeLimit << " seconds." << endl;
    }
};
int main()
{
#ifndef ONLINE_JUDGE
    freopen("../input.txt", "r", stdin);
    freopen("../output.txt", "w", stdout);
#endif
    ios_base::sync_with_stdio(0);
    cin.tie(0);
    int requestLimit = 3;
    int timeLimit = 30;
    RateLimiter rateLimiter(requestLimit, timeLimit);
    rateLimiter.hitRequest(1, 1);
    rateLimiter.hitRequest(1, 10);
    rateLimiter.hitRequest(1, 20);
    rateLimiter.hitRequest(1, 30);
    rateLimiter.hitRequest(1, 40);
    rateLimiter.hitRequest(1, 50);
    rateLimiter.displayStats(1, 50);
    rateLimiter.cleanup(50);
    rateLimiter.displayStats(1, 50);
    rateLimiter.getRequestsRemaining(1, 50);
    return 0;
}