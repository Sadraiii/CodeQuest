# How CodeQuest looks

CodeQuest is a set of painted wooden toys standing in poster landscapes. The heroes, bosses and props are the toys, and the four regions are the posters. The dashboard (`Components/Pages/Dashboard.razor`) is the reference page.

## Rules

1. **Flat paint.** Shapes are flat colour. No outlines around panels, no shadows, no gradients, no glow, no blur.
2. **A picture carries the page.** A page about a region, a boss or a hero shows it large. Don't stand in for it with an icon in a tinted square.
3. **Lists before cards.** Things of the same kind are rows with a hairline between them. Use `.card` only for something that is one object, such as a certificate, a shop item or a form. Don't build a grid of equal cards, and don't put cards inside cards.
4. **One red button per screen.** `.btn-primary` is the next thing to do. Everything else is `.btn-ghost` or a link.
5. **The region sets the colours.** Put `data-region="python|csharp|blazor|rest-apis"` on the element. `--accent`, `--sky`, `--near` and the rest follow, in both themes.
6. **Plain words, sentence case.** No all-caps labels, no small label above every heading, no dashes as decoration. A number needs a word that says what it counts.
7. **Colour is never the only sign.** Pair it with a word, an icon or a shape.
8. **Movement answers the learner.** A hit, a reward or an unlocked chapter may move. Nothing moves just to look alive, and reduced motion is respected.

## Parts

| Part | Use |
| --- | --- |
| `.banner.full-bleed` with `<Landscape Region="python" />` and `.banner-text` | A page or section header standing in a region |
| `<Sprite Name="fig-mage" Height="160" />` | Any drawing. `Sprite.ForClass(class)` and `Sprite.ForBoss(trackSlug)` pick heroes and bosses |
| `<LessonBand Region="python" />` | A low strip of landscape above reading and code pages |
| `<RegionMap />` | A region's lessons as stops on a winding road |
| `<PathTrail />` | The road through a region |
| `<Icon Name="check" Size="16" />` | Small interface signs only |
| `.section-head` | A section heading with a link or a count at the end |
| `.quest-list` and `.quest` | Rows with a mark, text and a reward |
| `.meta-row` and `.chip` | Short facts under a title |

The drawings are symbols in `Components/Shared/ArtSheet.razor`. Fonts are Gabarito for headings and buttons, Hanken Grotesk for text and IBM Plex Mono for code.

## CSS

Tokens are at the top of `wwwroot/app.css`. Use a token instead of a hex colour: they hold a light and a dark value through `light-dark()`. Text on `--accent` is `--on-accent`; text on yellow, wood or a tier colour is `--ink`; text on a sky is `--sky-ink`.

Bands that reach both edges use `cqw`, not `vw`: `.shell` is a container, and `100vw` would include the scrollbar.

Styles for one page go in that page's own section of `app.css`.

## Before a page is done

- Light and dark, English and Danish, at 1360, 1000 and 390 pixels wide.
- No sideways scrolling and nothing clipped. Danish words are longer.
- Every action works with the keyboard and shows where the focus is.
- On a phone, the next question or answer comes into view by itself, also with the phone on its side.
- Text never crosses the sun, the moon or the hero, in either theme.
- Text goes through `T("English text")`, numbers through `Formatting.Number`, and numbers in styles through `Formatting.Css`.
