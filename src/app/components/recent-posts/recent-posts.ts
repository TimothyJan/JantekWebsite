import { Component, computed, input } from '@angular/core';
import { RouterLink } from '@angular/router';

export interface RecentPost {
  link: string;
  image: string;
  imageAlt: string;
  title: string;
  excerpt: string;
}

// Add or reorder posts here and every blog post page updates.
const RECENT_POSTS: RecentPost[] = [
    {
    link: '/jta250-uapocket-time-clock',
    image: 'assets/images/JTA-250UAPocket.jpg',
    imageAlt: 'JTA250 UA-Pocket Time Clock',
    title: 'UniFi Access Time Clock: Use Your UA-Pocket Key Fobs for Time & Attendance',
    excerpt: 'Already using Ubiquiti UniFi Access in your building? Your employees can now use the same UniFi Access Pocket Keyfob (UA-Pocket)',
  },
  {
    link: '/jta550-rosslare-time-clock-with-temperature-scanner',
    image: 'assets/images/News-JTA550-Face-Reader-Time-Clock-with-Temperature-Reader.jpg',
    imageAlt: 'JTA550T Time Clock',
    title: 'JTA550T Time Clock with Temperature Scanner',
    excerpt: 'Built with high-accuracy thermal imaging technology, JTA550T is a special version of FaceSCAN terminal, designed to enforce contactless fever detection,',
  },
  {
    link: '/california_consumer_privacy_act',
    image: 'assets/images/Blogs-California-Consumer-Privacy-Act-opt.jpg',
    imageAlt: 'CCPA Compliance',
    title: 'California Consumer Privacy Act (CCPA) Biometric Compliance',
    excerpt: 'The California Consumer Privacy Act (CCPA)1, officially referenced as AB-375, is a bill passed by Governor Jerry Brown on June 28, 2018',
  },
  {
    link: '/nj-paid-sick-leave-act-for-new-jersey-customers',
    image: 'assets/images/Blogs-NJ-Paid-Sick-Leave.jpg',
    imageAlt: 'NJ Paid Sick Leave Act',
    title: 'NJ PAID SICK LEAVE ACT (for New Jersey customers)',
    excerpt: 'New Jersey Paid Sick Leave Act – effective Oct. 29, 2018: Employees will accrue one hour of paid sick leave',
  },
];

@Component({
  selector: 'app-recent-posts',
  imports: [RouterLink],
  templateUrl: './recent-posts.html',
  styleUrl: './recent-posts.css',
})
export class RecentPosts {
  /** Heading shown above the list. */
  title = input('Recent Posts');

  /** Route of the current post (e.g. '/my-post') so it is not listed in its own recent posts. */
  exclude = input('');

  /** Maximum number of posts to show. */
  limit = input(3);

  visiblePosts = computed(() =>
    RECENT_POSTS
      .filter(post => post.link !== this.exclude())
      .slice(0, this.limit())
  );
}
