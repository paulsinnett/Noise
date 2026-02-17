# Experiments with Unity Perlin noise

Adjustment apparently added by Kristofer Schlachter

https://github.com/kristofe/GameEngine/blob/8f5c37956a27459b16249442c15450f0ff183046/game/source/Engine/Perlin.h

```c++

/*
 *  Perlin.h
 *  iPhone
 *
 *  Created by Kristofer Schlachter on 8/29/09.
 *  Copyright 2009 Gotham Wave Games, Inc. All rights reserved.
 *
 */

		// Returns noise between 0 - 1
		static float NoiseNormalized(float x, float y)
		{
			//-0.697 - 0.795 + 0.697
			float value = Noise(x, y);
			
			/* Replacing division with multipling by the inverse as a decial
			 0.793+0.69 	= 1.483
			 1/1.483		= 0.67430883345
			 */
			//value = (value + 0.69F) / (0.793F + 0.69F);
			value = (value + 0.69F) *0.67430883345F;
			return value;
		};
```

http://www.gothamwavegames.com/ilava
