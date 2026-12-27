import React, { useEffect, useState } from 'react';
import {
  Sparkles,
  Copy,
  Check,
  CheckCircle2,
  XCircle,
  Trash2,
  Loader2,
  Instagram,
  Facebook,
  Edit3,
  Save,
  Camera
} from 'lucide-react';
import { WatchListing } from '../types';
import {
  marketingApi,
  MarketingContentItem,
  GenerateMarketingContentPayload
} from '../services/api/marketingApi';

interface SocialAiPanelProps {
  sellerId: number;
  listings: WatchListing[];
  showToast: (title: string, message: string, type?: 'success' | 'error' | 'info') => void;
}

export const SocialAiPanel: React.FC<SocialAiPanelProps> = ({
  sellerId,
  listings,
  showToast
}) => {
  const [contents, setContents] = useState<MarketingContentItem[]>([]);
  const [isLoading, setIsLoading] = useState(false);
  const [isGenerating, setIsGenerating] = useState(false);

  const [selectedListingId, setSelectedListingId] = useState<string>('');
  const [platform, setPlatform] = useState<GenerateMarketingContentPayload['platform']>('instagram');
  const [contentType, setContentType] = useState<GenerateMarketingContentPayload['contentType']>('reel_script');
  const [topic, setTopic] = useState('');
  const [tone, setTone] = useState('Authentic Indian horology & collector storytelling');

  const [copiedId, setCopiedId] = useState<number | null>(null);
  const [editingId, setEditingId] = useState<number | null>(null);
  const [editDraft, setEditDraft] = useState<{
    headline: string;
    caption: string;
    hashtags: string;
    callToAction: string;
  }>({ headline: '', caption: '', hashtags: '', callToAction: '' });

  const loadContents = async () => {
    if (!sellerId) return;
    setIsLoading(true);
    try {
      const data = await marketingApi.getContents(sellerId);
      setContents(Array.isArray(data) ? data : []);
    } catch {
      // Service may not be running locally yet
      setContents([]);
    } finally {
      setIsLoading(false);
    }
  };

  useEffect(() => {
    loadContents();
  }, [sellerId]);

  const handleGenerate = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!sellerId) return;

    setIsGenerating(true);
    try {
      const created = await marketingApi.generateContent({
        sellerId,
        listingId: selectedListingId ? Number(selectedListingId) : undefined,
        platform,
        contentType,
        topic: topic.trim() || undefined,
        tone: tone.trim() || undefined
      });
      setContents((prev) => [created, ...prev]);
      showToast('Draft Generated', 'Gemini created a new HMT social post draft for your review.', 'success');
    } catch (err: any) {
      showToast('Generation Failed', err?.message || 'Could not reach MarketingAgent API.', 'error');
    } finally {
      setIsGenerating(false);
    }
  };

  const handleCopy = async (item: MarketingContentItem) => {
    const fullText = [
      item.headline,
      '',
      item.caption,
      '',
      item.callToAction,
      item.productUrl ? `🔗 ${item.productUrl}` : '',
      '',
      item.hashtags
    ]
      .filter((line, idx, arr) => !(line === '' && arr[idx - 1] === ''))
      .join('\n');

    try {
      await navigator.clipboard.writeText(fullText);
      setCopiedId(item.id);
      showToast('Copied to Clipboard', 'Ready to paste into Instagram or Facebook HMT Groups.', 'success');
      setTimeout(() => setCopiedId(null), 2000);
    } catch {
      showToast('Copy Failed', 'Please select and copy the text manually.', 'error');
    }
  };

  const handleApprove = async (id: number) => {
    try {
      const updated = await marketingApi.approveContent(id);
      setContents((prev) => prev.map((c) => (c.id === id ? updated : c)));
      showToast('Approved', 'Post marked as Approved and ready to publish.', 'success');
    } catch (err: any) {
      showToast('Error', err?.message || 'Failed to approve draft.', 'error');
    }
  };

  const handleReject = async (id: number) => {
    try {
      const updated = await marketingApi.rejectContent(id);
      setContents((prev) => prev.map((c) => (c.id === id ? updated : c)));
    } catch (err: any) {
      showToast('Error', err?.message || 'Failed to reject draft.', 'error');
    }
  };

  const handleDelete = async (id: number) => {
    try {
      await marketingApi.deleteContent(id);
      setContents((prev) => prev.filter((c) => c.id !== id));
    } catch (err: any) {
      showToast('Error', err?.message || 'Failed to delete draft.', 'error');
    }
  };

  const startEdit = (item: MarketingContentItem) => {
    setEditingId(item.id);
    setEditDraft({
      headline: item.headline,
      caption: item.caption,
      hashtags: item.hashtags,
      callToAction: item.callToAction
    });
  };

  const saveEdit = async (id: number) => {
    try {
      const updated = await marketingApi.updateContent(id, editDraft);
      setContents((prev) => prev.map((c) => (c.id === id ? updated : c)));
      setEditingId(null);
      showToast('Saved', 'Draft changes saved.', 'success');
    } catch (err: any) {
      showToast('Save Failed', err?.message || 'Could not update draft.', 'error');
    }
  };

  return (
    <div className="space-y-6">
      {/* Generator Card */}
      <form
        onSubmit={handleGenerate}
        className="p-6 rounded-3xl bg-[#FFFFFF] border border-[#E5DFD5] shadow-2xs space-y-4"
      >
        <div className="flex items-center justify-between gap-4">
          <div className="flex items-center gap-2.5">
            <div className="w-9 h-9 rounded-xl bg-[#FAF8F5] border border-[#E5DFD5] flex items-center justify-center text-[#967139]">
              <Sparkles className="w-4 h-4" />
            </div>
            <div>
              <h2 className="text-base font-serif font-bold text-[#1C1917]">
                HMT Social AI Studio (Gemini)
              </h2>
              <p className="text-xs text-[#78716C]">
                Generate collector-accurate Instagram Reels, Carousels, and Facebook Group posts from your live inventory.
              </p>
            </div>
          </div>
        </div>

        <div className="grid grid-cols-1 md:grid-cols-3 gap-3">
          <div>
            <label className="block text-[11px] font-semibold text-[#57534E] mb-1">
              Watch Listing (or General HMT Topic)
            </label>
            <select
              value={selectedListingId}
              onChange={(e) => setSelectedListingId(e.target.value)}
              className="w-full bg-[#FAF8F5] border border-[#D8D0C5] rounded-xl px-3 py-2 text-xs text-[#1C1917] focus:outline-none focus:border-[#967139]"
            >
              <option value="">General HMT / Available HMT Stock</option>
              {listings.map((w) => (
                <option key={w.id} value={w.id}>
                  {w.brand} {w.model} — ₹{w.price.toLocaleString('en-IN')} ({w.status})
                </option>
              ))}
            </select>
          </div>

          <div>
            <label className="block text-[11px] font-semibold text-[#57534E] mb-1">Platform</label>
            <select
              value={platform}
              onChange={(e) =>
                setPlatform(e.target.value as GenerateMarketingContentPayload['platform'])
              }
              className="w-full bg-[#FAF8F5] border border-[#D8D0C5] rounded-xl px-3 py-2 text-xs text-[#1C1917] focus:outline-none focus:border-[#967139]"
            >
              <option value="instagram">Instagram</option>
              <option value="facebook_group">Facebook Collector Group</option>
              <option value="facebook_page">Facebook Page</option>
            </select>
          </div>

          <div>
            <label className="block text-[11px] font-semibold text-[#57534E] mb-1">Format</label>
            <select
              value={contentType}
              onChange={(e) =>
                setContentType(e.target.value as GenerateMarketingContentPayload['contentType'])
              }
              className="w-full bg-[#FAF8F5] border border-[#D8D0C5] rounded-xl px-3 py-2 text-xs text-[#1C1917] focus:outline-none focus:border-[#967139]"
            >
              <option value="reel_script">Instagram Reel Script</option>
              <option value="carousel">Carousel / Photo Post</option>
              <option value="group_post">Collector Group Listing Post</option>
              <option value="heritage_story">HMT Heritage / Educational Story</option>
            </select>
          </div>
        </div>

        <div className="grid grid-cols-1 md:grid-cols-2 gap-3">
          <div>
            <label className="block text-[11px] font-semibold text-[#57534E] mb-1">
              Optional Topic / Angle
            </label>
            <input
              type="text"
              value={topic}
              onChange={(e) => setTopic(e.target.value)}
              placeholder="e.g. How to spot an original HMT dial / Mechanical 0231 story"
              className="w-full bg-[#FAF8F5] border border-[#D8D0C5] rounded-xl px-3 py-2 text-xs text-[#1C1917] focus:outline-none focus:border-[#967139]"
            />
          </div>
          <div>
            <label className="block text-[11px] font-semibold text-[#57534E] mb-1">Tone</label>
            <input
              type="text"
              value={tone}
              onChange={(e) => setTone(e.target.value)}
              className="w-full bg-[#FAF8F5] border border-[#D8D0C5] rounded-xl px-3 py-2 text-xs text-[#1C1917] focus:outline-none focus:border-[#967139]"
            />
          </div>
        </div>

        <div className="flex justify-end">
          <button
            type="submit"
            disabled={isGenerating}
            className="inline-flex items-center gap-2 bg-[#1C1917] hover:bg-[#2D2A26] disabled:opacity-60 text-[#FAF8F5] text-xs font-bold px-5 py-2.5 rounded-xl transition-colors"
          >
            {isGenerating ? (
              <>
                <Loader2 className="w-4 h-4 animate-spin text-[#C5A880]" />
                <span>Generating with Gemini...</span>
              </>
            ) : (
              <>
                <Sparkles className="w-4 h-4 text-[#C5A880]" />
                <span>Generate Social Draft</span>
              </>
            )}
          </button>
        </div>
      </form>

      {/* Draft & Approval Queue */}
      <div className="space-y-3">
        <h3 className="text-sm font-bold text-[#1C1917]">
          Content Approval Queue ({contents.length})
        </h3>

        {isLoading ? (
          <div className="p-8 text-center text-xs text-[#78716C] bg-[#FFFFFF] rounded-2xl border border-[#E5DFD5]">
            Loading generated drafts...
          </div>
        ) : contents.length === 0 ? (
          <div className="p-8 text-center text-xs text-[#78716C] bg-[#FFFFFF] rounded-2xl border border-[#E5DFD5]">
            No drafts yet. Pick an HMT watch or topic above and click <strong>Generate Social Draft</strong>.
          </div>
        ) : (
          contents.map((item) => {
            const isEditing = editingId === item.id;
            return (
              <div
                key={item.id}
                className="p-5 rounded-2xl bg-[#FFFFFF] border border-[#E5DFD5] space-y-3 shadow-2xs"
              >
                <div className="flex flex-wrap items-center justify-between gap-2">
                  <div className="flex items-center gap-2 text-xs">
                    {item.platform.includes('instagram') ? (
                      <Instagram className="w-4 h-4 text-[#967139]" />
                    ) : (
                      <Facebook className="w-4 h-4 text-[#967139]" />
                    )}
                    <span className="font-bold text-[#1C1917]">{item.watchModel}</span>
                    <span className="px-2 py-0.5 rounded-full bg-[#FAF8F5] border border-[#E5DFD5] text-[10px] font-semibold text-[#57534E]">
                      {item.platform} · {item.contentType}
                    </span>
                    <span
                      className={`px-2 py-0.5 rounded-full text-[10px] font-bold ${
                        item.status === 'Approved'
                          ? 'bg-emerald-50 text-emerald-700 border border-emerald-200'
                          : item.status === 'Rejected'
                          ? 'bg-red-50 text-red-700 border border-red-200'
                          : 'bg-amber-50 text-amber-700 border border-amber-200'
                      }`}
                    >
                      {item.status}
                    </span>
                  </div>

                  <div className="flex items-center gap-1.5">
                    <button
                      type="button"
                      onClick={() => handleCopy(item)}
                      className="inline-flex items-center gap-1 px-2.5 py-1.5 rounded-lg text-[11px] font-semibold bg-[#FAF8F5] hover:bg-[#EDE8E0] border border-[#D8D0C5] text-[#1C1917]"
                    >
                      {copiedId === item.id ? (
                        <>
                          <Check className="w-3.5 h-3.5 text-emerald-600" />
                          <span>Copied</span>
                        </>
                      ) : (
                        <>
                          <Copy className="w-3.5 h-3.5 text-[#967139]" />
                          <span>Copy Post</span>
                        </>
                      )}
                    </button>
                    {!isEditing && (
                      <button
                        type="button"
                        onClick={() => startEdit(item)}
                        className="p-1.5 rounded-lg bg-[#FAF8F5] hover:bg-[#EDE8E0] border border-[#D8D0C5] text-[#57534E]"
                        title="Edit"
                      >
                        <Edit3 className="w-3.5 h-3.5" />
                      </button>
                    )}
                    {item.status !== 'Approved' && (
                      <button
                        type="button"
                        onClick={() => handleApprove(item.id)}
                        className="inline-flex items-center gap-1 px-2.5 py-1.5 rounded-lg text-[11px] font-semibold bg-emerald-600 hover:bg-emerald-700 text-white"
                      >
                        <CheckCircle2 className="w-3.5 h-3.5" />
                        <span>Approve</span>
                      </button>
                    )}
                    {item.status === 'Draft' && (
                      <button
                        type="button"
                        onClick={() => handleReject(item.id)}
                        className="p-1.5 rounded-lg bg-[#FAF8F5] hover:bg-red-50 border border-[#D8D0C5] text-red-600"
                        title="Reject"
                      >
                        <XCircle className="w-3.5 h-3.5" />
                      </button>
                    )}
                    <button
                      type="button"
                      onClick={() => handleDelete(item.id)}
                      className="p-1.5 rounded-lg bg-[#FAF8F5] hover:bg-red-50 border border-[#D8D0C5] text-[#78716C] hover:text-red-600"
                      title="Delete"
                    >
                      <Trash2 className="w-3.5 h-3.5" />
                    </button>
                  </div>
                </div>

                {isEditing ? (
                  <div className="space-y-2 pt-2">
                    <input
                      type="text"
                      value={editDraft.headline}
                      onChange={(e) => setEditDraft({ ...editDraft, headline: e.target.value })}
                      className="w-full bg-[#FAF8F5] border border-[#D8D0C5] rounded-xl px-3 py-2 text-xs font-bold text-[#1C1917]"
                    />
                    <textarea
                      rows={4}
                      value={editDraft.caption}
                      onChange={(e) => setEditDraft({ ...editDraft, caption: e.target.value })}
                      className="w-full bg-[#FAF8F5] border border-[#D8D0C5] rounded-xl px-3 py-2 text-xs text-[#1C1917]"
                    />
                    <input
                      type="text"
                      value={editDraft.hashtags}
                      onChange={(e) => setEditDraft({ ...editDraft, hashtags: e.target.value })}
                      className="w-full bg-[#FAF8F5] border border-[#D8D0C5] rounded-xl px-3 py-2 text-xs text-[#967139]"
                    />
                    <div className="flex justify-end gap-2">
                      <button
                        type="button"
                        onClick={() => setEditingId(null)}
                        className="px-3 py-1.5 rounded-lg text-xs border border-[#D8D0C5] text-[#57534E]"
                      >
                        Cancel
                      </button>
                      <button
                        type="button"
                        onClick={() => saveEdit(item.id)}
                        className="inline-flex items-center gap-1 px-3 py-1.5 rounded-lg text-xs font-bold bg-[#1C1917] text-[#FAF8F5]"
                      >
                        <Save className="w-3.5 h-3.5 text-[#C5A880]" />
                        <span>Save</span>
                      </button>
                    </div>
                  </div>
                ) : (
                  <div className="space-y-2 text-xs">
                    <p className="font-bold text-[#1C1917] text-sm">{item.headline}</p>
                    <p className="text-[#44403C] whitespace-pre-line leading-relaxed">{item.caption}</p>
                    {item.callToAction && (
                      <p className="font-semibold text-[#1C1917]">CTA: {item.callToAction}</p>
                    )}
                    {item.hashtags && <p className="text-[#967139]">{item.hashtags}</p>}
                    {item.imageIdea && (
                      <div className="flex items-start gap-1.5 text-[11px] text-[#78716C] bg-[#FAF8F5] border border-[#E5DFD5] rounded-xl p-2.5">
                        <Camera className="w-3.5 h-3.5 text-[#967139] shrink-0 mt-0.5" />
                        <span>
                          <strong>Visual / Reel Shot Idea:</strong> {item.imageIdea}
                        </span>
                      </div>
                    )}
                  </div>
                )}
              </div>
            );
          })
        )}
      </div>
    </div>
  );
};
