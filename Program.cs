//*****************************************************************************
//** 65. Valid Number                                               leetcode **
//*****************************************************************************
//** A sign may lead, a digit must appear,                                   **
//** A dot may drift, but only once, I fear.                                 **
//** An e demands new digits in its wake,                                    **
//** One steady pass decides what numbers make.                              **
//*****************************************************************************

bool isNumber(char* s) {
    int i = 0;
    bool seenDigit = false;
    bool seenDot = false;
    bool seenExp = false;

    if (s[i] == '+' || s[i] == '-')
    {
        i++;
    }

    for (; s[i] != '\0'; i++)
    {
        if (s[i] >= '0' && s[i] <= '9')
        {
            seenDigit = true;
        }
        else if (s[i] == '.')
        {
            if (seenDot || seenExp)
            {
                return false;
            }
            seenDot = true;
        }
        else if (s[i] == 'e' || s[i] == 'E')
        {
            if (!seenDigit || seenExp)
            {
                return false;
            }
            seenExp = true;
            seenDigit = false;

            if (s[i + 1] == '+' || s[i + 1] == '-')
            {
                i++;
            }
        }
        else
        {
            return false;
        }
    }

    return seenDigit;
}
