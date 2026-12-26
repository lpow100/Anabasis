# Contributing
Thank you for taking time to contribute to Anabasis, this mod like many others is a passion project so any help is greatly appreciated
## Bugs/Issues
If there is any bugs or issues, open a Github issue for the problem

For Github issues please include:

 - The system/hardware you are running
 - The version of the mod this is happening on
 - What happened

## Pull Requests
Pull requests should have a title describing what is being merged

Their body should be a description of what is changed

If you are not an exisiting developer, please try to include a decent amount of information in the body

## Style Guidelines
 - Anything constant should be in `CAPS_SNAKE_CASE`

 - Variables and parameters should be in `camelCase`

 - Functions, types, and classes should be in `PascalCase`

 - Operators should have spaces around them:
    `x = 3 * 3`
 - Ternarys should be formatted like so:

    `(condition) ? thing1 : thing2`

 - Use **4 spaces** and not tabs

 - Comments start with space + a capital letter and don't end with a `.`

    `// This code is super cool`

 - Curly braces are always on the next line and conditionals on one line have a space

    ```
    if (something) return;
    else
    {

    }
    ```

## Organization
**Common:** things that will be reused throughout code, such as utilties

**Core:** Things that are core to the mod, such as systems and ModPlayers

**Content:** All of the mod content, such as items and bosses

## AI Policy
AI is discouraged when contributing to Anabasis, please avoid excessive AI usage and try to keep AI to a minimum

AI should not be used for any art, sfx or music
