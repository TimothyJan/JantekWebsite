import { Component } from '@angular/core';
import { RouterLink } from '@angular/router';

export interface BlogPost {
  link: string;
  image: string;
  imageAlt: string;
  title: string;
  excerpt: string;
  date: string;
}

// Add or reorder posts here and the blogs page updates. Newest first.
const BLOG_POSTS: BlogPost[] = [
  {
    link: '/jta250-uapocket-time-clock',
    image: 'assets/images/JTA-250UAPocket.jpg',
    imageAlt: 'JTA250-UA Pocket Time Clock',
    title: 'Time Clock for UA Pocket Key Fobs',
    excerpt: 'Use your existing UA Pocket key fobs for time & attendance. Jantek’s JTA250-UA Pocket Time Clock can read standard UA Pocket',
    date: 'November 30, 2026',
  },
  {
    link: '/jta550-rosslare-time-clock-with-temperature-scanner',
    image: 'assets/images/News-JTA550-Face-Reader-Time-Clock-with-Temperature-Reader.jpg',
    imageAlt: 'JTA550T Time Clock',
    title: 'JTA550T Time Clock with Temperature Scanner',
    excerpt: 'Built with high-accuracy thermal imaging technology, JTA550T is a special version of FaceSCAN terminal, designed to enforce contactless fever detection,',
    date: 'December 21, 2021',
  },
  {
    link: '/california_consumer_privacy_act',
    image: 'assets/images/Blogs-California-Consumer-Privacy-Act-opt.jpg',
    imageAlt: 'CCPA Compliance',
    title: 'California Consumer Privacy Act (CCPA) Biometric Compliance',
    excerpt: 'The California Consumer Privacy Act (CCPA)1, officially referenced as AB-375, is a bill passed by Governor Jerry Brown on June 28, 2018',
    date: 'December 31, 2019',
  },
  {
    link: '/nj-paid-sick-leave-act-for-new-jersey-customers',
    image: 'assets/images/Blogs-NJ-Paid-Sick-Leave.jpg',
    imageAlt: 'NJ Paid Sick Leave Act',
    title: 'NJ PAID SICK LEAVE ACT (for New Jersey customers)',
    excerpt: 'New Jersey Paid Sick Leave Act – effective Oct. 29, 2018: Employees will accrue one hour of paid sick leave',
    date: 'October 29, 2018',
  },
  {
    link: '/jantek-jupiter-web-time-time-and-attendance-saas-software',
    image: 'assets/images/Blog-Banner-Jantek-Web-Time-Cloud-based-Time-and-Attendance-SaaS-Solution.jpg',
    imageAlt: 'Jantek Web Time SaaS',
    title: 'JANTEK WEB TIME – CLOUD-BASED TIME AND ATTENDANCE SAAS SOLUTION PRODUCT RELEASE',
    excerpt: 'Product News: July 27, 2016 Jantek is proud to announce the release of Web Time, their cloud-based time and attendance',
    date: 'July 27, 2016',
  },
  {
    link: '/payroll-based-journal',
    image: 'assets/images/pbj-report.png',
    imageAlt: 'ACA Payroll Based Journal',
    title: 'ACA – Payroll Based Journal',
    excerpt: 'Jantek is pleased to announce a time & attendance solution for Nursing Homes to meet the ACA Payroll-Based Journal reporting',
    date: 'July 1, 2016',
  },
  {
    link: '/jta250-rosslare-face-reader-time-clock',
    image: 'assets/images/face-scan.jpg',
    imageAlt: 'JTA-150 FaceSCAN Time Clock',
    title: 'JTA-150 FaceSCAN Time Clock',
    excerpt: 'The JTA-150 FaceSCAN Time Clock works with Jantek’s standard Windows Time & Attendance software and the powerful client/server SQL Time & Attendance',
    date: 'June 28, 2016',
  },
  {
    link: '/daylight',
    image: 'assets/images/Blogs-News-Resources.jpg',
    imageAlt: 'Daylight Saving Time',
    title: 'How to Adjust Jantek Time Clocks for Daylight Saving Time?',
    excerpt: 'In accordance with the Energy Policy Act of 2005, Daylight Saving Time will now begin on the second Sunday in',
    date: 'June 27, 2016',
  },
  {
    link: '/upgrade_831-832',
    image: 'assets/images/Blogs-News-Resources.jpg',
    imageAlt: 'Jantek Jupiter 8.31 and 8.32 Upgrade',
    title: 'Jantek Jupiter 8.31 and 8.32 Time & Attendance Software Upgrade',
    excerpt: 'If you are still using the 16-bit 8.32 version of the Jupiter Time & Attendance application (or TimeZone v8.32), we strongly recommend',
    date: 'June 27, 2016',
  },
  {
    link: '/clock_ethernet_upgrade',
    image: 'assets/images/Blogs-News-Resources.jpg',
    imageAlt: 'Ethernet Time Clock Upgrade',
    title: 'Ethernet Time Clock Upgrade',
    excerpt: 'Upgrade your Serial time clock or Modem Dialup clock to Ethernet. Save time on data collection & have almost real-time',
    date: 'June 27, 2016',
  },
  {
    link: '/jta250-hid-time-clock',
    image: 'assets/images/JTA-250HID.jpg',
    imageAlt: 'JTA250-HID Time Clock',
    title: 'JTA250-HID Time Clock',
    excerpt: 'Use your existing HID prox cards for time & attendance. Jantek’s JTA250-HID Time Clock can read standard 26-bit, 34-bit, 36-bit Wiegand format HID prox',
    date: 'June 26, 2016',
  },
];

@Component({
  selector: 'app-blogs',
  imports: [RouterLink],
  templateUrl: './blogs.html',
  styleUrl: './blogs.css',
})
export class Blogs {
  posts = BLOG_POSTS;
}
