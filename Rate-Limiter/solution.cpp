#include <bits/stdc++.h>
using namespace std;
int requestLimit = 3;
int timeLimit = 60;
unordered_map<int, list<int>> userRequestTime;
bool isAllowed(int userID, int currentTime){
    //write code here
    auto &userRequestTimeList = userRequestTime[userID];
    while (!userRequestTimeList.empty() && currentTime - userRequestTimeList.front() >= timeLimit) {
        userRequestTimeList.pop_front();
    }
    if(userRequestTimeList.size() < requestLimit) {
        userRequestTimeList.push_back(currentTime);
        return true;
    }
    return false;
}
bool hitRequest(int userID, int currentTime){
    if(isAllowed(userID, currentTime)) {
        cout << "Request allowed for user " << userID << " at time " << currentTime << endl;
        return true;
    } else {
        cout << "Request denied for user " << userID << " at time " << currentTime << endl;
        return false;
    }

}
int main()
{
#ifndef ONLINE_JUDGE
    freopen("../../input.txt", "r", stdin);
    freopen("../../output.txt", "w", stdout);
#endif
    ios_base::sync_with_stdio(0);
    cin.tie(0);
    cout.tie(0);
    int t;
    cin >> t;
    while (t--)
    {
        //write code here
    }
    return 0;
}