# Interaction design system

Iteration 09E provides a small shared interaction layer for Gradivo's existing monochromatic interface. It does not alter the approved logo, content hierarchy, authentication workflow, assessment evaluation, or guest-result lifecycle.

## Interaction principles

- Hover is temporary and is applied only inside `@media (hover: hover) and (pointer: fine)`. Primary actions darken and lift slightly; secondary actions gain an off-white fill; text actions strengthen their underline; inputs and answer options strengthen their border.
- Selection is persistent. Assessment answer options remain visually selected through the native checked control, while hover never selects or submits an answer.
- `:focus-visible` provides a consistent three-pixel outline. Native semantics, labels, tab order, and touch targets are retained.
- Touch feedback uses active/pressed styles and persistent selected state, without JavaScript hover emulation or sticky touch hover.
- Transitions use 150ms timing. Reduced-motion preferences remove transition and animation duration.

## Shared conventions

`primary-action`, `secondary-action`, `text-action`, `input-control`, and `answer-option` are the reusable interaction classes. Disabled controls lower opacity and retain a non-actionable cursor. Account status messages use `status-message` with error, success, or information variants; an icon and role communicate the state without relying on colour alone.

## Assessment and feedback

Multiple-choice options distinguish default, hover, focus, pressed, and checked states. Submitted correctness remains the responsibility of the existing assessment flow. Feedback uses restrained green or red accents plus text and symbols. Progress width transitions are short and disabled for reduced motion.

## Future pages

Future Iteration 10 pages should reuse these classes and patterns rather than introducing one-off hover or focus treatments. New interactive elements must provide visible hover where supported, focus-visible feedback, touch pressed feedback, and accessible disabled/error states.
