public class Solution {
    public int MinRectanglesToCoverPoints(int[][] points, int w) {
        Array.Sort(points, (a,b) => a[0].CompareTo(b[0]));

        int rectangles = 1;
        int startX = points[0][0];

        for(int i = 1; i < points.Length; i++) {
            if(points[i][0] > startX + w) {
                rectangles++;
                startX = points[i][0];
            }
        }

        return rectangles;
    }
}