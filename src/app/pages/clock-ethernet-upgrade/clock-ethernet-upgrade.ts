import { Component } from '@angular/core';
import { RouterLink } from '@angular/router';
import { BlogBanner } from '../../components/blog-banner/blog-banner';
import { RecentPosts } from '../../components/recent-posts/recent-posts';

@Component({
  selector: 'app-clock-ethernet-upgrade',
  imports: [RouterLink, BlogBanner, RecentPosts],
  templateUrl: './clock-ethernet-upgrade.html',
  styleUrl: './clock-ethernet-upgrade.css',
})
export class ClockEthernetUpgrade {}
