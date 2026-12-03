import { Component } from '@angular/core';
import { RouterLink } from '@angular/router';
import { RecentPosts } from '../../components/recent-posts/recent-posts';
import { BlogBanner } from '../../components/blog-banner/blog-banner';

@Component({
  selector: 'app-upgrade-831-832',
  imports: [RouterLink, RecentPosts, BlogBanner],
  templateUrl: './upgrade-831-832.html',
  styleUrl: './upgrade-831-832.css',
})
export class Upgrade831832 {}
