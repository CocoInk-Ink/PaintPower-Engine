/*
    Toolbox/Time/Time.cs
    Copyright (c) 2026 CocoInk Software.

    The xPaint Project, PaintPower Engine/Toolbox.
*/

using System;

namespace Toolbox.Time;

public class Time
{
    public Date Now;
    public int getHour() {
        return Now.Hour;
    }
    
    public int getMinute() {
        return Now.Minute;
    }
    public int getSecond() {
        return Now.Second;
    }

    public int getMillisecond() {
        return Now.Millisecond;
    }

    public string getBuildTime()
    {
        return Now.getBuildTimestamp();
    }

    public Time() {
        Now = CachedTimer.GetCachedTimer();
    }
}