import { Component } from '@angular/core';
import { RouterLink } from '@angular/router';
import { BlogBanner } from '../../components/blog-banner/blog-banner';
import { RecentPosts } from '../../components/recent-posts/recent-posts';

@Component({
  selector: 'app-daylight',
  imports: [RouterLink, BlogBanner, RecentPosts],
  templateUrl: './daylight.html',
  styleUrl: './daylight.css',
})
export class Daylight {}
