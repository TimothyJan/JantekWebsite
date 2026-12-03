import { Component, input } from '@angular/core';

@Component({
  selector: 'app-blog-banner',
  templateUrl: './blog-banner.html',
  styleUrl: './blog-banner.css',
})
export class BlogBanner {
  /** Banner heading text. */
  title = input('NEWS & RESOURCES');

  /** Background image path (no leading slash, so the base href is respected). */
  image = input('assets/images/Blog-Banner-News-and-Resources-1.jpg');

  /** Alt text for the background image. */
  imageAlt = input('News and Resources Banner');
}
