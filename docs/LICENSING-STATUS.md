# Licensing status — approval verification required

## What is currently present

The verified main baseline contains a root LICENSE with the MIT License text. This milestone preserves that file and makes no change to its contents.

The Provenistem catalog branch currently records IDEA-000011 as adopted and describes the proposed split as:
- MIT for engine, tooling, shader, and UI source code.
- CC-BY-SA-4.0 for official narrative writing and visual art.

That catalog record also states that the owner explicitly approved the split. However, the project checkpoint that raised this issue reported that the actual owner approval message was not present in the execution evidence.

## Current treatment

The dual-license approval is **not independently verified in this execution**. A catalog field, commit message, timestamp, or agent assertion is not a substitute for the owner's approval message when approval evidence has been specifically called into question.

Accordingly, this branch:
- Preserves the existing root LICENSE unchanged.
- Does not create CONTENT-LICENSE.md.
- Does not modify or reinterpret the existing license files on the Provenistem branch.
- Does not claim that official game writing or artwork has been relicensed.
- Avoids adding production narrative or art assets in this milestone.

Before implementing a split license, obtain or locate the owner's explicit approval and confirm the intended scope of the content license. Then update the catalog and repository legal files together in a separately reviewed change.

This note records the verification boundary; it does not decide whether the owner approved the proposal in an earlier conversation.
