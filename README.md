A secure, professional .NET Core console application for sending individual, bulk and grouped and branded emails via Brevo SMTP relay, designed specifically for Crossware365 business communications that can send 300 secure emails per day.

**🚀 Features**

**🔒 Security & Reliability**

- **End-to-End Secure Communication**: TLS 1.2/1.3 encryption for all SMTP connections
- **Credential Protection**: Sensitive credentials stored in separate, git-ignored configuration files
- **No External Dependencies**: Images embedded as base64 to prevent external tracking and blocking
- **Rate Limiting Protection**: Built-in delays between emails to prevent triggering spam filters

**🎨 Professional Branding**

- **Embedded Crossware365 Logo**: Base64-encoded PNG logo ensures consistent display across all email clients
- **Responsive HTML Templates**: Professionally designed templates that work on desktop and mobile
- **Brand Consistency**: Maintains Crossware365 branding and colour scheme throughout all communications

**📊 Flexible Recipient Management**

- **Group Email Support**: Send to predefined groups (Developers, Managers, Clients, etc.)
- **Individual Contacts**: Support for individual recipient targeting
- **Custom Recipients**: Ad-hoc email address support for one-off communications
- **Template System**: Multiple pre-configured email templates for different use cases

**🛡️ Anti-Spam & Deliverability Features**

**✅ Why Crossware365** **Emails Won’t Go to Spam**

1. **Proper Authentication**
    - Uses Brevo's authenticated SMTP relay service
    - SPF/DKIM/DMARC compliant through Brevo's infrastructure
    - TLS encryption for secure transmission
2. **Content Best Practices**
    - Proper HTML structure with text alternatives
    - No spam trigger words or excessive punctuation
    - Balanced text-to-image ratio (embedded images only)
    - Professional, business-appropriate content
3. **Technical Compliance**
    - Valid unsubscribe mechanism (through Brevo)
    - Proper headers and MIME formatting
    - Consistent from addresses matching domain
    - Reasonable sending pace with built-in delays
4. **Reputation Management**
    - Uses established Brevo email infrastructure
    - Consistent sending patterns
    - Authenticated business domain
